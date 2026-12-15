using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public class SimulatedHttpMessageHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        "Sending HttpRequest".WriteLine(MessageType.Diagnostic);

        await Task.Delay(TimeSpan.FromSeconds(3));

        var prompt = await request.Content!.ReadAsStringAsync(cancellationToken);

        "Response HttpRequest".WriteLine(MessageType.Diagnostic);

        return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent($"AI response: {prompt}")
        };

    }
}
