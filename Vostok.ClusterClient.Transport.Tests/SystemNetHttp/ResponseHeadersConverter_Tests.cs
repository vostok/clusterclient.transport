using System.Linq;
using System.Net.Http;
using FluentAssertions;
using NUnit.Framework;
using Vostok.Clusterclient.Core.Model;
using Vostok.Clusterclient.Transport.SystemNetHttp.Header;

namespace Vostok.Clusterclient.Transport.Tests.SystemNetHttp
{
    [TestFixture]
    internal class ResponseHeadersConverter_Tests
    {
        [Test]
        public void Should_merge_response_and_content_headers_preserving_order_and_value_formatting()
        {
            using (var message = new HttpResponseMessage {Content = new ByteArrayContent(new byte[0])})
            {
                for (var i = 0; i < 16; i++)
                    message.Headers.TryAddWithoutValidation("X-Header-" + i, "value-" + i).Should().BeTrue();
                message.Headers.TryAddWithoutValidation("X-Shared", "response").Should().BeTrue();
                message.Headers.TryAddWithoutValidation("X-Multiple", new[] {"first", "second"}).Should().BeTrue();
                message.Content.Headers.TryAddWithoutValidation("x-shared", "content").Should().BeTrue();
                message.Content.Headers.ContentLength = 123;

                var headers = ResponseHeadersConverter.Convert(message);

                headers.Names.Should().Equal(Enumerable.Range(0, 16).Select(i => "X-Header-" + i)
                    .Concat(new[] {"x-shared", "X-Multiple", HeaderNames.ContentLength}));
                for (var i = 0; i < 16; i++)
                    headers["X-Header-" + i].Should().Be("value-" + i);
                headers["X-Shared"].Should().Be("content");
                headers["X-Multiple"].Should().Be("first,second");
                headers.ContentLength.Should().Be("123");
                message.Headers.GetValues("X-Shared").Should().Equal("response");
            }
        }

        [Test]
        public void Should_convert_separate_header_sets_without_sharing_mutable_state()
        {
            using (var message = new HttpResponseMessage())
            {
                ResponseHeadersConverter.Convert(message.Headers).Should().BeSameAs(Headers.Empty);
                message.Headers.TryAddWithoutValidation("X-Trailer", new[] {"first", "second"}).Should().BeTrue();
                var first = ResponseHeadersConverter.Convert(message.Headers);
                message.Headers.Add("X-Trailer", "third");

                var second = ResponseHeadersConverter.Convert(message.Headers);

                first["X-Trailer"].Should().Be("first,second");
                second["X-Trailer"].Should().Be("first,second,third");
            }
        }
    }
}
