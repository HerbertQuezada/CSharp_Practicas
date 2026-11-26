// Install the C# / .NET helper library from twilio.com/docs/csharp/install

using System;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using Twilio.Exceptions;

string accountSid = "";
string authToken = "";

TwilioClient.Init(accountSid, authToken);
//En la version gratis no te deja cambiar el cuerpo del mensaje y la version paga esta cariñosa en precio
try
{
    var message = await MessageResource.CreateAsync(
        body: "sms_account_alerts",
        from: new PhoneNumber("+17372508034"),
        to: new PhoneNumber("+18099777071")
    );

    Console.WriteLine($"Mensaje enviado: {message.Sid}");
}
catch (ApiException ex)
{
    Console.WriteLine($"Error Twilio: {ex.Code}");
    Console.WriteLine($"Mensaje: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}