using RestSharp;
using Newtonsoft.Json.Linq;
using FluentAssertions;
using System.Net;
using Reqnroll;

[Binding]
public class ApiSteps
{
    private RestClient? client;
    private RestRequest? request;
    private RestResponse? response;

    [Given(@"API base url ""([^""]*)""")]
    public void GivenApiBaseUrl(string baseUrl)
    {
        client = new RestClient(baseUrl);
    }

    [Given(@"path ""([^""]*)""")]
    public void GivenPath(string path)
    {
        request = new RestRequest(path, Method.Get);
    }

    [When(@"GET request is executed")]
    public void WhenGetRequestIsExecuted()
    {
        response = client!.Execute(request!);
    }

    [Then(@"status code equals (\d+)")]
    public void ThenStatusCodeEquals(int expectedStatus)
    
    {
            Console.WriteLine($"📊 StatusCode Value: {(int)response!.StatusCode}");  

        response!.StatusCode.Should().Be((HttpStatusCode)expectedStatus);
    }

    [Then(@"response json ""([^""]*)"" equals ""([^""]*)""")]
public void ThenResponseJsonEquals(string property, string expectedValue)
{
    var json = JObject.Parse(response!.Content!);
        json[property]!.ToString().Should().Be(expectedValue);  // "post code" → "90210"
    }


    [When(@"GET method with path params country ""([^""]*)"" and postal code ""([^""]*)""")]
    public void WhenGetMethodWithPathParams(string country, string zipcode)
    {
        request = new RestRequest($"{country}/{zipcode}", Method.Get);
        response = client!.Execute(request!);
    }


}

