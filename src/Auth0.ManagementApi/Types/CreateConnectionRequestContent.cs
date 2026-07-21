// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Diagnostics.CodeAnalysis;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(CreateConnectionRequestContent.JsonConverter))]
[Serializable]
public record CreateConnectionRequestContent
{
    [SetsRequiredMembers]
    internal CreateConnectionRequestContent(string type, object? value)
    {
        Strategy = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Ad"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Ad value)
    {
        Strategy = "ad";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Adfs"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Adfs value)
    {
        Strategy = "adfs";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Amazon"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Amazon value)
    {
        Strategy = "amazon";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Apple"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Apple value)
    {
        Strategy = "apple";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Auth0Oidc"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Auth0Oidc value)
    {
        Strategy = "auth0-oidc";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Auth0"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Auth0 value)
    {
        Strategy = "auth0";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Baidu"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Baidu value)
    {
        Strategy = "baidu";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Bitbucket"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Bitbucket value)
    {
        Strategy = "bitbucket";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Bitly"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Bitly value)
    {
        Strategy = "bitly";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Box"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Box value)
    {
        Strategy = "box";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Custom"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Custom value)
    {
        Strategy = "custom";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Daccount"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Daccount value)
    {
        Strategy = "daccount";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Dropbox"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Dropbox value)
    {
        Strategy = "dropbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Dwolla"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Dwolla value)
    {
        Strategy = "dwolla";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Email"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Email value)
    {
        Strategy = "email";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.EvernoteSandbox"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.EvernoteSandbox value)
    {
        Strategy = "evernote-sandbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Evernote"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Evernote value)
    {
        Strategy = "evernote";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Exact"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Exact value)
    {
        Strategy = "exact";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Facebook"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Facebook value)
    {
        Strategy = "facebook";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Fitbit"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Fitbit value)
    {
        Strategy = "fitbit";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Github"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Github value)
    {
        Strategy = "github";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.GoogleApps"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.GoogleApps value)
    {
        Strategy = "google-apps";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.GoogleOauth2"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.GoogleOauth2 value)
    {
        Strategy = "google-oauth2";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Instagram"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Instagram value)
    {
        Strategy = "instagram";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Ip"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Ip value)
    {
        Strategy = "ip";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Line"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Line value)
    {
        Strategy = "line";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Linkedin"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Linkedin value)
    {
        Strategy = "linkedin";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Oauth1"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Oauth1 value)
    {
        Strategy = "oauth1";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Oauth2"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Oauth2 value)
    {
        Strategy = "oauth2";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Office365"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Office365 value)
    {
        Strategy = "office365";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Oidc"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Oidc value)
    {
        Strategy = "oidc";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Okta"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Okta value)
    {
        Strategy = "okta";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.PaypalSandbox"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.PaypalSandbox value)
    {
        Strategy = "paypal-sandbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Paypal"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Paypal value)
    {
        Strategy = "paypal";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Pingfederate"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Pingfederate value)
    {
        Strategy = "pingfederate";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Planningcenter"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Planningcenter value)
    {
        Strategy = "planningcenter";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.SalesforceCommunity"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.SalesforceCommunity value)
    {
        Strategy = "salesforce-community";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.SalesforceSandbox"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.SalesforceSandbox value)
    {
        Strategy = "salesforce-sandbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Salesforce"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Salesforce value)
    {
        Strategy = "salesforce";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Samlp"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Samlp value)
    {
        Strategy = "samlp";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Sharepoint"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Sharepoint value)
    {
        Strategy = "sharepoint";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Shop"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Shop value)
    {
        Strategy = "shop";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Shopify"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Shopify value)
    {
        Strategy = "shopify";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Sms"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Sms value)
    {
        Strategy = "sms";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Soundcloud"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Soundcloud value)
    {
        Strategy = "soundcloud";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Thirtysevensignals"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Thirtysevensignals value)
    {
        Strategy = "thirtysevensignals";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Twitter"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Twitter value)
    {
        Strategy = "twitter";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Untappd"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Untappd value)
    {
        Strategy = "untappd";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Vkontakte"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Vkontakte value)
    {
        Strategy = "vkontakte";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Waad"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Waad value)
    {
        Strategy = "waad";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Weibo"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Weibo value)
    {
        Strategy = "weibo";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Windowslive"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Windowslive value)
    {
        Strategy = "windowslive";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Wordpress"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Wordpress value)
    {
        Strategy = "wordpress";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Yahoo"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Yahoo value)
    {
        Strategy = "yahoo";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateConnectionRequestContent with <see cref="CreateConnectionRequestContent.Yandex"/>.
    /// </summary>
    public CreateConnectionRequestContent(CreateConnectionRequestContent.Yandex value)
    {
        Strategy = "yandex";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("strategy")]
    public string Strategy { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    [Optional]
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Use of this property is NOT RECOMMENDED. Use the PATCH /v2/connections/{id}/clients endpoint to enable the connection for a set of clients.
    /// </summary>
    [Optional]
    [JsonPropertyName("enabled_clients")]
    public IEnumerable<string>? EnabledClients { get; set; }

    [Optional]
    [JsonPropertyName("is_domain_connection")]
    public bool? IsDomainConnection { get; set; }

    [Optional]
    [JsonPropertyName("metadata")]
    public Dictionary<string, string?>? Metadata { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "ad"
    /// </summary>
    public bool IsAd => Strategy == "ad";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "adfs"
    /// </summary>
    public bool IsAdfs => Strategy == "adfs";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "amazon"
    /// </summary>
    public bool IsAmazon => Strategy == "amazon";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "apple"
    /// </summary>
    public bool IsApple => Strategy == "apple";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "auth0-oidc"
    /// </summary>
    public bool IsAuth0Oidc => Strategy == "auth0-oidc";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "auth0"
    /// </summary>
    public bool IsAuth0 => Strategy == "auth0";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "baidu"
    /// </summary>
    public bool IsBaidu => Strategy == "baidu";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "bitbucket"
    /// </summary>
    public bool IsBitbucket => Strategy == "bitbucket";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "bitly"
    /// </summary>
    public bool IsBitly => Strategy == "bitly";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "box"
    /// </summary>
    public bool IsBox => Strategy == "box";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "custom"
    /// </summary>
    public bool IsCustom => Strategy == "custom";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "daccount"
    /// </summary>
    public bool IsDaccount => Strategy == "daccount";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "dropbox"
    /// </summary>
    public bool IsDropbox => Strategy == "dropbox";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "dwolla"
    /// </summary>
    public bool IsDwolla => Strategy == "dwolla";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "email"
    /// </summary>
    public bool IsEmail => Strategy == "email";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "evernote-sandbox"
    /// </summary>
    public bool IsEvernoteSandbox => Strategy == "evernote-sandbox";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "evernote"
    /// </summary>
    public bool IsEvernote => Strategy == "evernote";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "exact"
    /// </summary>
    public bool IsExact => Strategy == "exact";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "facebook"
    /// </summary>
    public bool IsFacebook => Strategy == "facebook";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "fitbit"
    /// </summary>
    public bool IsFitbit => Strategy == "fitbit";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "github"
    /// </summary>
    public bool IsGithub => Strategy == "github";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "google-apps"
    /// </summary>
    public bool IsGoogleApps => Strategy == "google-apps";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "google-oauth2"
    /// </summary>
    public bool IsGoogleOauth2 => Strategy == "google-oauth2";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "instagram"
    /// </summary>
    public bool IsInstagram => Strategy == "instagram";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "ip"
    /// </summary>
    public bool IsIp => Strategy == "ip";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "line"
    /// </summary>
    public bool IsLine => Strategy == "line";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "linkedin"
    /// </summary>
    public bool IsLinkedin => Strategy == "linkedin";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "oauth1"
    /// </summary>
    public bool IsOauth1 => Strategy == "oauth1";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "oauth2"
    /// </summary>
    public bool IsOauth2 => Strategy == "oauth2";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "office365"
    /// </summary>
    public bool IsOffice365 => Strategy == "office365";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "oidc"
    /// </summary>
    public bool IsOidc => Strategy == "oidc";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "okta"
    /// </summary>
    public bool IsOkta => Strategy == "okta";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "paypal-sandbox"
    /// </summary>
    public bool IsPaypalSandbox => Strategy == "paypal-sandbox";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "paypal"
    /// </summary>
    public bool IsPaypal => Strategy == "paypal";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "pingfederate"
    /// </summary>
    public bool IsPingfederate => Strategy == "pingfederate";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "planningcenter"
    /// </summary>
    public bool IsPlanningcenter => Strategy == "planningcenter";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "salesforce-community"
    /// </summary>
    public bool IsSalesforceCommunity => Strategy == "salesforce-community";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "salesforce-sandbox"
    /// </summary>
    public bool IsSalesforceSandbox => Strategy == "salesforce-sandbox";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "salesforce"
    /// </summary>
    public bool IsSalesforce => Strategy == "salesforce";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "samlp"
    /// </summary>
    public bool IsSamlp => Strategy == "samlp";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "sharepoint"
    /// </summary>
    public bool IsSharepoint => Strategy == "sharepoint";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "shop"
    /// </summary>
    public bool IsShop => Strategy == "shop";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "shopify"
    /// </summary>
    public bool IsShopify => Strategy == "shopify";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "sms"
    /// </summary>
    public bool IsSms => Strategy == "sms";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "soundcloud"
    /// </summary>
    public bool IsSoundcloud => Strategy == "soundcloud";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "thirtysevensignals"
    /// </summary>
    public bool IsThirtysevensignals => Strategy == "thirtysevensignals";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "twitter"
    /// </summary>
    public bool IsTwitter => Strategy == "twitter";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "untappd"
    /// </summary>
    public bool IsUntappd => Strategy == "untappd";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "vkontakte"
    /// </summary>
    public bool IsVkontakte => Strategy == "vkontakte";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "waad"
    /// </summary>
    public bool IsWaad => Strategy == "waad";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "weibo"
    /// </summary>
    public bool IsWeibo => Strategy == "weibo";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "windowslive"
    /// </summary>
    public bool IsWindowslive => Strategy == "windowslive";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "wordpress"
    /// </summary>
    public bool IsWordpress => Strategy == "wordpress";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "yahoo"
    /// </summary>
    public bool IsYahoo => Strategy == "yahoo";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "yandex"
    /// </summary>
    public bool IsYandex => Strategy == "yandex";

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAd"/> if <see cref="Strategy"/> is 'ad', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'ad'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentAd AsAd() =>
        IsAd
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentAd)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'ad'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs"/> if <see cref="Strategy"/> is 'adfs', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'adfs'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs AsAdfs() =>
        IsAdfs
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'adfs'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon"/> if <see cref="Strategy"/> is 'amazon', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'amazon'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon AsAmazon() =>
        IsAmazon
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'amazon'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentApple"/> if <see cref="Strategy"/> is 'apple', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'apple'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentApple AsApple() =>
        IsApple
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentApple)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'apple'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc"/> if <see cref="Strategy"/> is 'auth0-oidc', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'auth0-oidc'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc AsAuth0Oidc() =>
        IsAuth0Oidc
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'auth0-oidc'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0"/> if <see cref="Strategy"/> is 'auth0', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'auth0'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0 AsAuth0() =>
        IsAuth0
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'auth0'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu"/> if <see cref="Strategy"/> is 'baidu', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'baidu'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu AsBaidu() =>
        IsBaidu
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'baidu'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket"/> if <see cref="Strategy"/> is 'bitbucket', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'bitbucket'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket AsBitbucket() =>
        IsBitbucket
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'bitbucket'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBitly"/> if <see cref="Strategy"/> is 'bitly', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'bitly'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentBitly AsBitly() =>
        IsBitly
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentBitly)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'bitly'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBox"/> if <see cref="Strategy"/> is 'box', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'box'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentBox AsBox() =>
        IsBox
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentBox)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'box'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentCustom"/> if <see cref="Strategy"/> is 'custom', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'custom'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentCustom AsCustom() =>
        IsCustom
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentCustom)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'custom'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount"/> if <see cref="Strategy"/> is 'daccount', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'daccount'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount AsDaccount() =>
        IsDaccount
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'daccount'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox"/> if <see cref="Strategy"/> is 'dropbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'dropbox'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox AsDropbox() =>
        IsDropbox
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'dropbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla"/> if <see cref="Strategy"/> is 'dwolla', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'dwolla'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla AsDwolla() =>
        IsDwolla
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'dwolla'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentEmail"/> if <see cref="Strategy"/> is 'email', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'email'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentEmail AsEmail() =>
        IsEmail
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentEmail)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'email'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox"/> if <see cref="Strategy"/> is 'evernote-sandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'evernote-sandbox'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox AsEvernoteSandbox() =>
        IsEvernoteSandbox
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'evernote-sandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote"/> if <see cref="Strategy"/> is 'evernote', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'evernote'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote AsEvernote() =>
        IsEvernote
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'evernote'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentExact"/> if <see cref="Strategy"/> is 'exact', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'exact'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentExact AsExact() =>
        IsExact
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentExact)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'exact'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook"/> if <see cref="Strategy"/> is 'facebook', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'facebook'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook AsFacebook() =>
        IsFacebook
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'facebook'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit"/> if <see cref="Strategy"/> is 'fitbit', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'fitbit'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit AsFitbit() =>
        IsFitbit
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'fitbit'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub"/> if <see cref="Strategy"/> is 'github', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'github'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub AsGithub() =>
        IsGithub
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'github'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps"/> if <see cref="Strategy"/> is 'google-apps', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'google-apps'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps AsGoogleApps() =>
        IsGoogleApps
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'google-apps'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2"/> if <see cref="Strategy"/> is 'google-oauth2', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'google-oauth2'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2 AsGoogleOauth2() =>
        IsGoogleOauth2
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'google-oauth2'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram"/> if <see cref="Strategy"/> is 'instagram', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'instagram'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram AsInstagram() =>
        IsInstagram
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'instagram'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentIp"/> if <see cref="Strategy"/> is 'ip', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'ip'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentIp AsIp() =>
        IsIp
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentIp)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'ip'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentLine"/> if <see cref="Strategy"/> is 'line', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'line'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentLine AsLine() =>
        IsLine
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentLine)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'line'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin"/> if <see cref="Strategy"/> is 'linkedin', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'linkedin'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin AsLinkedin() =>
        IsLinkedin
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'linkedin'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1"/> if <see cref="Strategy"/> is 'oauth1', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'oauth1'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1 AsOauth1() =>
        IsOauth1
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'oauth1'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2"/> if <see cref="Strategy"/> is 'oauth2', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'oauth2'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2 AsOauth2() =>
        IsOauth2
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'oauth2'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365"/> if <see cref="Strategy"/> is 'office365', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'office365'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365 AsOffice365() =>
        IsOffice365
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'office365'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOidc"/> if <see cref="Strategy"/> is 'oidc', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'oidc'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentOidc AsOidc() =>
        IsOidc
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentOidc)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'oidc'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOkta"/> if <see cref="Strategy"/> is 'okta', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'okta'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentOkta AsOkta() =>
        IsOkta
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentOkta)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'okta'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox"/> if <see cref="Strategy"/> is 'paypal-sandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'paypal-sandbox'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox AsPaypalSandbox() =>
        IsPaypalSandbox
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'paypal-sandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal"/> if <see cref="Strategy"/> is 'paypal', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'paypal'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal AsPaypal() =>
        IsPaypal
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'paypal'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate"/> if <see cref="Strategy"/> is 'pingfederate', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'pingfederate'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate AsPingfederate() =>
        IsPingfederate
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'pingfederate'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter"/> if <see cref="Strategy"/> is 'planningcenter', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'planningcenter'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter AsPlanningcenter() =>
        IsPlanningcenter
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'planningcenter'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity"/> if <see cref="Strategy"/> is 'salesforce-community', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'salesforce-community'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity AsSalesforceCommunity() =>
        IsSalesforceCommunity
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'salesforce-community'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox"/> if <see cref="Strategy"/> is 'salesforce-sandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'salesforce-sandbox'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox AsSalesforceSandbox() =>
        IsSalesforceSandbox
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'salesforce-sandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce"/> if <see cref="Strategy"/> is 'salesforce', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'salesforce'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce AsSalesforce() =>
        IsSalesforce
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'salesforce'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSaml"/> if <see cref="Strategy"/> is 'samlp', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'samlp'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSaml AsSamlp() =>
        IsSamlp
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSaml)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'samlp'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint"/> if <see cref="Strategy"/> is 'sharepoint', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'sharepoint'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint AsSharepoint() =>
        IsSharepoint
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'sharepoint'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentShop"/> if <see cref="Strategy"/> is 'shop', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'shop'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentShop AsShop() =>
        IsShop
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentShop)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'shop'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentShopify"/> if <see cref="Strategy"/> is 'shopify', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'shopify'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentShopify AsShopify() =>
        IsShopify
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentShopify)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'shopify'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSms"/> if <see cref="Strategy"/> is 'sms', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'sms'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSms AsSms() =>
        IsSms
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSms)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'sms'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud"/> if <see cref="Strategy"/> is 'soundcloud', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'soundcloud'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud AsSoundcloud() =>
        IsSoundcloud
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'soundcloud'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals"/> if <see cref="Strategy"/> is 'thirtysevensignals', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'thirtysevensignals'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals AsThirtysevensignals() =>
        IsThirtysevensignals
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'thirtysevensignals'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter"/> if <see cref="Strategy"/> is 'twitter', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'twitter'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter AsTwitter() =>
        IsTwitter
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'twitter'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd"/> if <see cref="Strategy"/> is 'untappd', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'untappd'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd AsUntappd() =>
        IsUntappd
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'untappd'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte"/> if <see cref="Strategy"/> is 'vkontakte', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'vkontakte'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte AsVkontakte() =>
        IsVkontakte
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'vkontakte'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd"/> if <see cref="Strategy"/> is 'waad', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'waad'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd AsWaad() =>
        IsWaad
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'waad'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo"/> if <see cref="Strategy"/> is 'weibo', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'weibo'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo AsWeibo() =>
        IsWeibo
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'weibo'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive"/> if <see cref="Strategy"/> is 'windowslive', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'windowslive'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive AsWindowslive() =>
        IsWindowslive
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'windowslive'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress"/> if <see cref="Strategy"/> is 'wordpress', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'wordpress'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress AsWordpress() =>
        IsWordpress
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'wordpress'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo"/> if <see cref="Strategy"/> is 'yahoo', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'yahoo'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo AsYahoo() =>
        IsYahoo
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'yahoo'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentYandex"/> if <see cref="Strategy"/> is 'yandex', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'yandex'.</exception>
    public global::Auth0.ManagementApi.CreateConnectionRequestContentYandex AsYandex() =>
        IsYandex
            ? (global::Auth0.ManagementApi.CreateConnectionRequestContentYandex)Value!
            : throw new global::System.Exception(
                "CreateConnectionRequestContent.Strategy is not 'yandex'"
            );

    public T Match<T>(
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentAd, T> onAd,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs, T> onAdfs,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon, T> onAmazon,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentApple, T> onApple,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc, T> onAuth0Oidc,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0, T> onAuth0,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu, T> onBaidu,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket, T> onBitbucket,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentBitly, T> onBitly,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentBox, T> onBox,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentCustom, T> onCustom,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount, T> onDaccount,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox, T> onDropbox,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla, T> onDwolla,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentEmail, T> onEmail,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox,
            T
        > onEvernoteSandbox,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote, T> onEvernote,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentExact, T> onExact,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook, T> onFacebook,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit, T> onFitbit,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub, T> onGithub,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps, T> onGoogleApps,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2,
            T
        > onGoogleOauth2,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram, T> onInstagram,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentIp, T> onIp,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentLine, T> onLine,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin, T> onLinkedin,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1, T> onOauth1,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2, T> onOauth2,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365, T> onOffice365,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentOidc, T> onOidc,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentOkta, T> onOkta,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox,
            T
        > onPaypalSandbox,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal, T> onPaypal,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate,
            T
        > onPingfederate,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter,
            T
        > onPlanningcenter,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity,
            T
        > onSalesforceCommunity,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox,
            T
        > onSalesforceSandbox,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce, T> onSalesforce,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentSaml, T> onSamlp,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint, T> onSharepoint,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentShop, T> onShop,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentShopify, T> onShopify,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentSms, T> onSms,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud, T> onSoundcloud,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals,
            T
        > onThirtysevensignals,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter, T> onTwitter,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd, T> onUntappd,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte, T> onVkontakte,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd, T> onWaad,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo, T> onWeibo,
        Func<
            global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive,
            T
        > onWindowslive,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress, T> onWordpress,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo, T> onYahoo,
        Func<global::Auth0.ManagementApi.CreateConnectionRequestContentYandex, T> onYandex,
        Func<string, object?, T> onUnknown_
    )
    {
        return Strategy switch
        {
            "ad" => onAd(AsAd()),
            "adfs" => onAdfs(AsAdfs()),
            "amazon" => onAmazon(AsAmazon()),
            "apple" => onApple(AsApple()),
            "auth0-oidc" => onAuth0Oidc(AsAuth0Oidc()),
            "auth0" => onAuth0(AsAuth0()),
            "baidu" => onBaidu(AsBaidu()),
            "bitbucket" => onBitbucket(AsBitbucket()),
            "bitly" => onBitly(AsBitly()),
            "box" => onBox(AsBox()),
            "custom" => onCustom(AsCustom()),
            "daccount" => onDaccount(AsDaccount()),
            "dropbox" => onDropbox(AsDropbox()),
            "dwolla" => onDwolla(AsDwolla()),
            "email" => onEmail(AsEmail()),
            "evernote-sandbox" => onEvernoteSandbox(AsEvernoteSandbox()),
            "evernote" => onEvernote(AsEvernote()),
            "exact" => onExact(AsExact()),
            "facebook" => onFacebook(AsFacebook()),
            "fitbit" => onFitbit(AsFitbit()),
            "github" => onGithub(AsGithub()),
            "google-apps" => onGoogleApps(AsGoogleApps()),
            "google-oauth2" => onGoogleOauth2(AsGoogleOauth2()),
            "instagram" => onInstagram(AsInstagram()),
            "ip" => onIp(AsIp()),
            "line" => onLine(AsLine()),
            "linkedin" => onLinkedin(AsLinkedin()),
            "oauth1" => onOauth1(AsOauth1()),
            "oauth2" => onOauth2(AsOauth2()),
            "office365" => onOffice365(AsOffice365()),
            "oidc" => onOidc(AsOidc()),
            "okta" => onOkta(AsOkta()),
            "paypal-sandbox" => onPaypalSandbox(AsPaypalSandbox()),
            "paypal" => onPaypal(AsPaypal()),
            "pingfederate" => onPingfederate(AsPingfederate()),
            "planningcenter" => onPlanningcenter(AsPlanningcenter()),
            "salesforce-community" => onSalesforceCommunity(AsSalesforceCommunity()),
            "salesforce-sandbox" => onSalesforceSandbox(AsSalesforceSandbox()),
            "salesforce" => onSalesforce(AsSalesforce()),
            "samlp" => onSamlp(AsSamlp()),
            "sharepoint" => onSharepoint(AsSharepoint()),
            "shop" => onShop(AsShop()),
            "shopify" => onShopify(AsShopify()),
            "sms" => onSms(AsSms()),
            "soundcloud" => onSoundcloud(AsSoundcloud()),
            "thirtysevensignals" => onThirtysevensignals(AsThirtysevensignals()),
            "twitter" => onTwitter(AsTwitter()),
            "untappd" => onUntappd(AsUntappd()),
            "vkontakte" => onVkontakte(AsVkontakte()),
            "waad" => onWaad(AsWaad()),
            "weibo" => onWeibo(AsWeibo()),
            "windowslive" => onWindowslive(AsWindowslive()),
            "wordpress" => onWordpress(AsWordpress()),
            "yahoo" => onYahoo(AsYahoo()),
            "yandex" => onYandex(AsYandex()),
            _ => onUnknown_(Strategy, Value),
        };
    }

    public void Visit(
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentAd> onAd,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs> onAdfs,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon> onAmazon,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentApple> onApple,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc> onAuth0Oidc,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0> onAuth0,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu> onBaidu,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket> onBitbucket,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentBitly> onBitly,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentBox> onBox,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentCustom> onCustom,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount> onDaccount,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox> onDropbox,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla> onDwolla,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentEmail> onEmail,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox> onEvernoteSandbox,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote> onEvernote,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentExact> onExact,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook> onFacebook,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit> onFitbit,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub> onGithub,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps> onGoogleApps,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2> onGoogleOauth2,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram> onInstagram,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentIp> onIp,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentLine> onLine,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin> onLinkedin,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1> onOauth1,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2> onOauth2,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365> onOffice365,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentOidc> onOidc,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentOkta> onOkta,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox> onPaypalSandbox,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal> onPaypal,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate> onPingfederate,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter> onPlanningcenter,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity> onSalesforceCommunity,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox> onSalesforceSandbox,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce> onSalesforce,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSaml> onSamlp,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint> onSharepoint,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentShop> onShop,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentShopify> onShopify,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSms> onSms,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud> onSoundcloud,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals> onThirtysevensignals,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter> onTwitter,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd> onUntappd,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte> onVkontakte,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd> onWaad,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo> onWeibo,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive> onWindowslive,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress> onWordpress,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo> onYahoo,
        global::System.Action<global::Auth0.ManagementApi.CreateConnectionRequestContentYandex> onYandex,
        global::System.Action<string, object?> onUnknown_
    )
    {
        switch (Strategy)
        {
            case "ad":
                onAd(AsAd());
                break;
            case "adfs":
                onAdfs(AsAdfs());
                break;
            case "amazon":
                onAmazon(AsAmazon());
                break;
            case "apple":
                onApple(AsApple());
                break;
            case "auth0-oidc":
                onAuth0Oidc(AsAuth0Oidc());
                break;
            case "auth0":
                onAuth0(AsAuth0());
                break;
            case "baidu":
                onBaidu(AsBaidu());
                break;
            case "bitbucket":
                onBitbucket(AsBitbucket());
                break;
            case "bitly":
                onBitly(AsBitly());
                break;
            case "box":
                onBox(AsBox());
                break;
            case "custom":
                onCustom(AsCustom());
                break;
            case "daccount":
                onDaccount(AsDaccount());
                break;
            case "dropbox":
                onDropbox(AsDropbox());
                break;
            case "dwolla":
                onDwolla(AsDwolla());
                break;
            case "email":
                onEmail(AsEmail());
                break;
            case "evernote-sandbox":
                onEvernoteSandbox(AsEvernoteSandbox());
                break;
            case "evernote":
                onEvernote(AsEvernote());
                break;
            case "exact":
                onExact(AsExact());
                break;
            case "facebook":
                onFacebook(AsFacebook());
                break;
            case "fitbit":
                onFitbit(AsFitbit());
                break;
            case "github":
                onGithub(AsGithub());
                break;
            case "google-apps":
                onGoogleApps(AsGoogleApps());
                break;
            case "google-oauth2":
                onGoogleOauth2(AsGoogleOauth2());
                break;
            case "instagram":
                onInstagram(AsInstagram());
                break;
            case "ip":
                onIp(AsIp());
                break;
            case "line":
                onLine(AsLine());
                break;
            case "linkedin":
                onLinkedin(AsLinkedin());
                break;
            case "oauth1":
                onOauth1(AsOauth1());
                break;
            case "oauth2":
                onOauth2(AsOauth2());
                break;
            case "office365":
                onOffice365(AsOffice365());
                break;
            case "oidc":
                onOidc(AsOidc());
                break;
            case "okta":
                onOkta(AsOkta());
                break;
            case "paypal-sandbox":
                onPaypalSandbox(AsPaypalSandbox());
                break;
            case "paypal":
                onPaypal(AsPaypal());
                break;
            case "pingfederate":
                onPingfederate(AsPingfederate());
                break;
            case "planningcenter":
                onPlanningcenter(AsPlanningcenter());
                break;
            case "salesforce-community":
                onSalesforceCommunity(AsSalesforceCommunity());
                break;
            case "salesforce-sandbox":
                onSalesforceSandbox(AsSalesforceSandbox());
                break;
            case "salesforce":
                onSalesforce(AsSalesforce());
                break;
            case "samlp":
                onSamlp(AsSamlp());
                break;
            case "sharepoint":
                onSharepoint(AsSharepoint());
                break;
            case "shop":
                onShop(AsShop());
                break;
            case "shopify":
                onShopify(AsShopify());
                break;
            case "sms":
                onSms(AsSms());
                break;
            case "soundcloud":
                onSoundcloud(AsSoundcloud());
                break;
            case "thirtysevensignals":
                onThirtysevensignals(AsThirtysevensignals());
                break;
            case "twitter":
                onTwitter(AsTwitter());
                break;
            case "untappd":
                onUntappd(AsUntappd());
                break;
            case "vkontakte":
                onVkontakte(AsVkontakte());
                break;
            case "waad":
                onWaad(AsWaad());
                break;
            case "weibo":
                onWeibo(AsWeibo());
                break;
            case "windowslive":
                onWindowslive(AsWindowslive());
                break;
            case "wordpress":
                onWordpress(AsWordpress());
                break;
            case "yahoo":
                onYahoo(AsYahoo());
                break;
            case "yandex":
                onYandex(AsYandex());
                break;
            default:
                onUnknown_(Strategy, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAd"/> and returns true if successful.
    /// </summary>
    public bool TryAsAd(out global::Auth0.ManagementApi.CreateConnectionRequestContentAd? value)
    {
        if (Strategy == "ad")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentAd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs"/> and returns true if successful.
    /// </summary>
    public bool TryAsAdfs(out global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs? value)
    {
        if (Strategy == "adfs")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon"/> and returns true if successful.
    /// </summary>
    public bool TryAsAmazon(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon? value
    )
    {
        if (Strategy == "amazon")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentApple"/> and returns true if successful.
    /// </summary>
    public bool TryAsApple(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentApple? value
    )
    {
        if (Strategy == "apple")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentApple)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc"/> and returns true if successful.
    /// </summary>
    public bool TryAsAuth0Oidc(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc? value
    )
    {
        if (Strategy == "auth0-oidc")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0"/> and returns true if successful.
    /// </summary>
    public bool TryAsAuth0(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0? value
    )
    {
        if (Strategy == "auth0")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu"/> and returns true if successful.
    /// </summary>
    public bool TryAsBaidu(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu? value
    )
    {
        if (Strategy == "baidu")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket"/> and returns true if successful.
    /// </summary>
    public bool TryAsBitbucket(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket? value
    )
    {
        if (Strategy == "bitbucket")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBitly"/> and returns true if successful.
    /// </summary>
    public bool TryAsBitly(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentBitly? value
    )
    {
        if (Strategy == "bitly")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentBitly)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentBox"/> and returns true if successful.
    /// </summary>
    public bool TryAsBox(out global::Auth0.ManagementApi.CreateConnectionRequestContentBox? value)
    {
        if (Strategy == "box")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentBox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentCustom"/> and returns true if successful.
    /// </summary>
    public bool TryAsCustom(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentCustom? value
    )
    {
        if (Strategy == "custom")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentCustom)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount"/> and returns true if successful.
    /// </summary>
    public bool TryAsDaccount(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount? value
    )
    {
        if (Strategy == "daccount")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsDropbox(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox? value
    )
    {
        if (Strategy == "dropbox")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla"/> and returns true if successful.
    /// </summary>
    public bool TryAsDwolla(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla? value
    )
    {
        if (Strategy == "dwolla")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentEmail"/> and returns true if successful.
    /// </summary>
    public bool TryAsEmail(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentEmail? value
    )
    {
        if (Strategy == "email")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentEmail)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsEvernoteSandbox(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox? value
    )
    {
        if (Strategy == "evernote-sandbox")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote"/> and returns true if successful.
    /// </summary>
    public bool TryAsEvernote(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote? value
    )
    {
        if (Strategy == "evernote")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentExact"/> and returns true if successful.
    /// </summary>
    public bool TryAsExact(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentExact? value
    )
    {
        if (Strategy == "exact")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentExact)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook"/> and returns true if successful.
    /// </summary>
    public bool TryAsFacebook(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook? value
    )
    {
        if (Strategy == "facebook")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit"/> and returns true if successful.
    /// </summary>
    public bool TryAsFitbit(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit? value
    )
    {
        if (Strategy == "fitbit")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub"/> and returns true if successful.
    /// </summary>
    public bool TryAsGithub(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub? value
    )
    {
        if (Strategy == "github")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps"/> and returns true if successful.
    /// </summary>
    public bool TryAsGoogleApps(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps? value
    )
    {
        if (Strategy == "google-apps")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2"/> and returns true if successful.
    /// </summary>
    public bool TryAsGoogleOauth2(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2? value
    )
    {
        if (Strategy == "google-oauth2")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram"/> and returns true if successful.
    /// </summary>
    public bool TryAsInstagram(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram? value
    )
    {
        if (Strategy == "instagram")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentIp"/> and returns true if successful.
    /// </summary>
    public bool TryAsIp(out global::Auth0.ManagementApi.CreateConnectionRequestContentIp? value)
    {
        if (Strategy == "ip")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentIp)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentLine"/> and returns true if successful.
    /// </summary>
    public bool TryAsLine(out global::Auth0.ManagementApi.CreateConnectionRequestContentLine? value)
    {
        if (Strategy == "line")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentLine)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin"/> and returns true if successful.
    /// </summary>
    public bool TryAsLinkedin(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin? value
    )
    {
        if (Strategy == "linkedin")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1"/> and returns true if successful.
    /// </summary>
    public bool TryAsOauth1(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1? value
    )
    {
        if (Strategy == "oauth1")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2"/> and returns true if successful.
    /// </summary>
    public bool TryAsOauth2(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2? value
    )
    {
        if (Strategy == "oauth2")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365"/> and returns true if successful.
    /// </summary>
    public bool TryAsOffice365(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365? value
    )
    {
        if (Strategy == "office365")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOidc"/> and returns true if successful.
    /// </summary>
    public bool TryAsOidc(out global::Auth0.ManagementApi.CreateConnectionRequestContentOidc? value)
    {
        if (Strategy == "oidc")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentOidc)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentOkta"/> and returns true if successful.
    /// </summary>
    public bool TryAsOkta(out global::Auth0.ManagementApi.CreateConnectionRequestContentOkta? value)
    {
        if (Strategy == "okta")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentOkta)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsPaypalSandbox(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox? value
    )
    {
        if (Strategy == "paypal-sandbox")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal"/> and returns true if successful.
    /// </summary>
    public bool TryAsPaypal(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal? value
    )
    {
        if (Strategy == "paypal")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate"/> and returns true if successful.
    /// </summary>
    public bool TryAsPingfederate(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate? value
    )
    {
        if (Strategy == "pingfederate")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter"/> and returns true if successful.
    /// </summary>
    public bool TryAsPlanningcenter(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter? value
    )
    {
        if (Strategy == "planningcenter")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity"/> and returns true if successful.
    /// </summary>
    public bool TryAsSalesforceCommunity(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity? value
    )
    {
        if (Strategy == "salesforce-community")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsSalesforceSandbox(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox? value
    )
    {
        if (Strategy == "salesforce-sandbox")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce"/> and returns true if successful.
    /// </summary>
    public bool TryAsSalesforce(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce? value
    )
    {
        if (Strategy == "salesforce")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSaml"/> and returns true if successful.
    /// </summary>
    public bool TryAsSamlp(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentSaml? value
    )
    {
        if (Strategy == "samlp")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSaml)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint"/> and returns true if successful.
    /// </summary>
    public bool TryAsSharepoint(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint? value
    )
    {
        if (Strategy == "sharepoint")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentShop"/> and returns true if successful.
    /// </summary>
    public bool TryAsShop(out global::Auth0.ManagementApi.CreateConnectionRequestContentShop? value)
    {
        if (Strategy == "shop")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentShop)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentShopify"/> and returns true if successful.
    /// </summary>
    public bool TryAsShopify(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentShopify? value
    )
    {
        if (Strategy == "shopify")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentShopify)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSms"/> and returns true if successful.
    /// </summary>
    public bool TryAsSms(out global::Auth0.ManagementApi.CreateConnectionRequestContentSms? value)
    {
        if (Strategy == "sms")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSms)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud"/> and returns true if successful.
    /// </summary>
    public bool TryAsSoundcloud(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud? value
    )
    {
        if (Strategy == "soundcloud")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals"/> and returns true if successful.
    /// </summary>
    public bool TryAsThirtysevensignals(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals? value
    )
    {
        if (Strategy == "thirtysevensignals")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter"/> and returns true if successful.
    /// </summary>
    public bool TryAsTwitter(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter? value
    )
    {
        if (Strategy == "twitter")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd"/> and returns true if successful.
    /// </summary>
    public bool TryAsUntappd(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd? value
    )
    {
        if (Strategy == "untappd")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte"/> and returns true if successful.
    /// </summary>
    public bool TryAsVkontakte(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte? value
    )
    {
        if (Strategy == "vkontakte")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd"/> and returns true if successful.
    /// </summary>
    public bool TryAsWaad(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd? value
    )
    {
        if (Strategy == "waad")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo"/> and returns true if successful.
    /// </summary>
    public bool TryAsWeibo(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo? value
    )
    {
        if (Strategy == "weibo")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive"/> and returns true if successful.
    /// </summary>
    public bool TryAsWindowslive(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive? value
    )
    {
        if (Strategy == "windowslive")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress"/> and returns true if successful.
    /// </summary>
    public bool TryAsWordpress(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress? value
    )
    {
        if (Strategy == "wordpress")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo"/> and returns true if successful.
    /// </summary>
    public bool TryAsYahoo(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo? value
    )
    {
        if (Strategy == "yahoo")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.CreateConnectionRequestContentYandex"/> and returns true if successful.
    /// </summary>
    public bool TryAsYandex(
        out global::Auth0.ManagementApi.CreateConnectionRequestContentYandex? value
    )
    {
        if (Strategy == "yandex")
        {
            value = (global::Auth0.ManagementApi.CreateConnectionRequestContentYandex)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    /// <summary>
    /// Base properties for the discriminated union
    /// </summary>
    [Serializable]
    internal record BaseProperties
    {
        [Optional]
        [JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Use of this property is NOT RECOMMENDED. Use the PATCH /v2/connections/{id}/clients endpoint to enable the connection for a set of clients.
        /// </summary>
        [Optional]
        [JsonPropertyName("enabled_clients")]
        public IEnumerable<string>? EnabledClients { get; set; }

        [Optional]
        [JsonPropertyName("is_domain_connection")]
        public bool? IsDomainConnection { get; set; }

        [Optional]
        [JsonPropertyName("metadata")]
        public Dictionary<string, string?>? Metadata { get; set; }

        [JsonPropertyName("name")]
        public required string Name { get; set; }
    }

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<CreateConnectionRequestContent>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(CreateConnectionRequestContent).IsAssignableFrom(typeToConvert);

        public override CreateConnectionRequestContent Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("strategy", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'strategy'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'strategy' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'strategy' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'strategy' is null");

            // Strip properties owned by the union (discriminant and base properties) to prevent them from leaking into AdditionalProperties
            var jsonObject = System.Text.Json.Nodes.JsonObject.Create(json);
            jsonObject?.Remove("strategy");
            jsonObject?.Remove("name");
            jsonObject?.Remove("enabled_clients");
            jsonObject?.Remove("display_name");
            jsonObject?.Remove("is_domain_connection");
            jsonObject?.Remove("metadata");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "ad" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentAd?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentAd"
                        ),
                "adfs" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs"
                        ),
                "amazon" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon"
                        ),
                "apple" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentApple?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentApple"
                        ),
                "auth0-oidc" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc"
                        ),
                "auth0" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0"
                        ),
                "baidu" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu"
                        ),
                "bitbucket" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket"
                        ),
                "bitly" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentBitly?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentBitly"
                        ),
                "box" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentBox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentBox"
                        ),
                "custom" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentCustom?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentCustom"
                        ),
                "daccount" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount"
                        ),
                "dropbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox"
                        ),
                "dwolla" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla"
                        ),
                "email" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentEmail?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentEmail"
                        ),
                "evernote-sandbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox"
                        ),
                "evernote" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote"
                        ),
                "exact" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentExact?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentExact"
                        ),
                "facebook" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook"
                        ),
                "fitbit" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit"
                        ),
                "github" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub"
                        ),
                "google-apps" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps"
                        ),
                "google-oauth2" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2"
                        ),
                "instagram" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram"
                        ),
                "ip" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentIp?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentIp"
                        ),
                "line" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentLine?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentLine"
                        ),
                "linkedin" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin"
                        ),
                "oauth1" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1"
                        ),
                "oauth2" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2"
                        ),
                "office365" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365"
                        ),
                "oidc" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentOidc?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentOidc"
                        ),
                "okta" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentOkta?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentOkta"
                        ),
                "paypal-sandbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox"
                        ),
                "paypal" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal"
                        ),
                "pingfederate" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate"
                        ),
                "planningcenter" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter"
                        ),
                "salesforce-community" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity"
                        ),
                "salesforce-sandbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox"
                        ),
                "salesforce" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce"
                        ),
                "samlp" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSaml?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSaml"
                        ),
                "sharepoint" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint"
                        ),
                "shop" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentShop?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentShop"
                        ),
                "shopify" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentShopify?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentShopify"
                        ),
                "sms" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSms?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSms"
                        ),
                "soundcloud" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud"
                        ),
                "thirtysevensignals" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals"
                        ),
                "twitter" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter"
                        ),
                "untappd" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd"
                        ),
                "vkontakte" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte"
                        ),
                "waad" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd"
                        ),
                "weibo" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo"
                        ),
                "windowslive" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive"
                        ),
                "wordpress" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress"
                        ),
                "yahoo" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo"
                        ),
                "yandex" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.CreateConnectionRequestContentYandex?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.CreateConnectionRequestContentYandex"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            var baseProperties =
                json.Deserialize<CreateConnectionRequestContent.BaseProperties>(options)
                ?? throw new JsonException(
                    "Failed to deserialize CreateConnectionRequestContent.BaseProperties"
                );
            return new CreateConnectionRequestContent(discriminator, value)
            {
                DisplayName = baseProperties.DisplayName,
                EnabledClients = baseProperties.EnabledClients,
                IsDomainConnection = baseProperties.IsDomainConnection,
                Metadata = baseProperties.Metadata,
                Name = baseProperties.Name,
            };
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateConnectionRequestContent value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Strategy switch
                {
                    "ad" => JsonSerializer.SerializeToNode(value.Value, options),
                    "adfs" => JsonSerializer.SerializeToNode(value.Value, options),
                    "amazon" => JsonSerializer.SerializeToNode(value.Value, options),
                    "apple" => JsonSerializer.SerializeToNode(value.Value, options),
                    "auth0-oidc" => JsonSerializer.SerializeToNode(value.Value, options),
                    "auth0" => JsonSerializer.SerializeToNode(value.Value, options),
                    "baidu" => JsonSerializer.SerializeToNode(value.Value, options),
                    "bitbucket" => JsonSerializer.SerializeToNode(value.Value, options),
                    "bitly" => JsonSerializer.SerializeToNode(value.Value, options),
                    "box" => JsonSerializer.SerializeToNode(value.Value, options),
                    "custom" => JsonSerializer.SerializeToNode(value.Value, options),
                    "daccount" => JsonSerializer.SerializeToNode(value.Value, options),
                    "dropbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "dwolla" => JsonSerializer.SerializeToNode(value.Value, options),
                    "email" => JsonSerializer.SerializeToNode(value.Value, options),
                    "evernote-sandbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "evernote" => JsonSerializer.SerializeToNode(value.Value, options),
                    "exact" => JsonSerializer.SerializeToNode(value.Value, options),
                    "facebook" => JsonSerializer.SerializeToNode(value.Value, options),
                    "fitbit" => JsonSerializer.SerializeToNode(value.Value, options),
                    "github" => JsonSerializer.SerializeToNode(value.Value, options),
                    "google-apps" => JsonSerializer.SerializeToNode(value.Value, options),
                    "google-oauth2" => JsonSerializer.SerializeToNode(value.Value, options),
                    "instagram" => JsonSerializer.SerializeToNode(value.Value, options),
                    "ip" => JsonSerializer.SerializeToNode(value.Value, options),
                    "line" => JsonSerializer.SerializeToNode(value.Value, options),
                    "linkedin" => JsonSerializer.SerializeToNode(value.Value, options),
                    "oauth1" => JsonSerializer.SerializeToNode(value.Value, options),
                    "oauth2" => JsonSerializer.SerializeToNode(value.Value, options),
                    "office365" => JsonSerializer.SerializeToNode(value.Value, options),
                    "oidc" => JsonSerializer.SerializeToNode(value.Value, options),
                    "okta" => JsonSerializer.SerializeToNode(value.Value, options),
                    "paypal-sandbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "paypal" => JsonSerializer.SerializeToNode(value.Value, options),
                    "pingfederate" => JsonSerializer.SerializeToNode(value.Value, options),
                    "planningcenter" => JsonSerializer.SerializeToNode(value.Value, options),
                    "salesforce-community" => JsonSerializer.SerializeToNode(value.Value, options),
                    "salesforce-sandbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "salesforce" => JsonSerializer.SerializeToNode(value.Value, options),
                    "samlp" => JsonSerializer.SerializeToNode(value.Value, options),
                    "sharepoint" => JsonSerializer.SerializeToNode(value.Value, options),
                    "shop" => JsonSerializer.SerializeToNode(value.Value, options),
                    "shopify" => JsonSerializer.SerializeToNode(value.Value, options),
                    "sms" => JsonSerializer.SerializeToNode(value.Value, options),
                    "soundcloud" => JsonSerializer.SerializeToNode(value.Value, options),
                    "thirtysevensignals" => JsonSerializer.SerializeToNode(value.Value, options),
                    "twitter" => JsonSerializer.SerializeToNode(value.Value, options),
                    "untappd" => JsonSerializer.SerializeToNode(value.Value, options),
                    "vkontakte" => JsonSerializer.SerializeToNode(value.Value, options),
                    "waad" => JsonSerializer.SerializeToNode(value.Value, options),
                    "weibo" => JsonSerializer.SerializeToNode(value.Value, options),
                    "windowslive" => JsonSerializer.SerializeToNode(value.Value, options),
                    "wordpress" => JsonSerializer.SerializeToNode(value.Value, options),
                    "yahoo" => JsonSerializer.SerializeToNode(value.Value, options),
                    "yandex" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["strategy"] = value.Strategy;
            var basePropertiesJson =
                JsonSerializer.SerializeToNode(
                    new CreateConnectionRequestContent.BaseProperties
                    {
                        DisplayName = value.DisplayName,
                        EnabledClients = value.EnabledClients,
                        IsDomainConnection = value.IsDomainConnection,
                        Metadata = value.Metadata,
                        Name = value.Name,
                    },
                    options
                )
                ?? throw new JsonException(
                    "Failed to serialize CreateConnectionRequestContent.BaseProperties"
                );
            foreach (var property in basePropertiesJson.AsObject())
            {
                json[property.Key] = property.Value;
            }
            json.WriteTo(writer, options);
        }

        public override CreateConnectionRequestContent ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new CreateConnectionRequestContent(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateConnectionRequestContent value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Strategy);
        }
    }

    /// <summary>
    /// Discriminated union type for ad
    /// </summary>
    [Serializable]
    public struct Ad
    {
        public Ad(global::Auth0.ManagementApi.CreateConnectionRequestContentAd value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentAd Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Ad(
            global::Auth0.ManagementApi.CreateConnectionRequestContentAd value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for adfs
    /// </summary>
    [Serializable]
    public struct Adfs
    {
        public Adfs(global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Adfs(
            global::Auth0.ManagementApi.CreateConnectionRequestContentAdfs value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for amazon
    /// </summary>
    [Serializable]
    public struct Amazon
    {
        public Amazon(global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Amazon(
            global::Auth0.ManagementApi.CreateConnectionRequestContentAmazon value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for apple
    /// </summary>
    [Serializable]
    public struct Apple
    {
        public Apple(global::Auth0.ManagementApi.CreateConnectionRequestContentApple value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentApple Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Apple(
            global::Auth0.ManagementApi.CreateConnectionRequestContentApple value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for auth0-oidc
    /// </summary>
    [Serializable]
    public struct Auth0Oidc
    {
        public Auth0Oidc(global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Auth0Oidc(
            global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0Oidc value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for auth0
    /// </summary>
    [Serializable]
    public struct Auth0
    {
        public Auth0(global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Auth0(
            global::Auth0.ManagementApi.CreateConnectionRequestContentAuth0 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for baidu
    /// </summary>
    [Serializable]
    public struct Baidu
    {
        public Baidu(global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Baidu(
            global::Auth0.ManagementApi.CreateConnectionRequestContentBaidu value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for bitbucket
    /// </summary>
    [Serializable]
    public struct Bitbucket
    {
        public Bitbucket(global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Bitbucket(
            global::Auth0.ManagementApi.CreateConnectionRequestContentBitbucket value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for bitly
    /// </summary>
    [Serializable]
    public struct Bitly
    {
        public Bitly(global::Auth0.ManagementApi.CreateConnectionRequestContentBitly value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentBitly Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Bitly(
            global::Auth0.ManagementApi.CreateConnectionRequestContentBitly value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for box
    /// </summary>
    [Serializable]
    public struct Box
    {
        public Box(global::Auth0.ManagementApi.CreateConnectionRequestContentBox value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentBox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Box(
            global::Auth0.ManagementApi.CreateConnectionRequestContentBox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for custom
    /// </summary>
    [Serializable]
    public struct Custom
    {
        public Custom(global::Auth0.ManagementApi.CreateConnectionRequestContentCustom value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentCustom Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Custom(
            global::Auth0.ManagementApi.CreateConnectionRequestContentCustom value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for daccount
    /// </summary>
    [Serializable]
    public struct Daccount
    {
        public Daccount(global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Daccount(
            global::Auth0.ManagementApi.CreateConnectionRequestContentDaccount value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for dropbox
    /// </summary>
    [Serializable]
    public struct Dropbox
    {
        public Dropbox(global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Dropbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentDropbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for dwolla
    /// </summary>
    [Serializable]
    public struct Dwolla
    {
        public Dwolla(global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Dwolla(
            global::Auth0.ManagementApi.CreateConnectionRequestContentDwolla value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for email
    /// </summary>
    [Serializable]
    public struct Email
    {
        public Email(global::Auth0.ManagementApi.CreateConnectionRequestContentEmail value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentEmail Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Email(
            global::Auth0.ManagementApi.CreateConnectionRequestContentEmail value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for evernote-sandbox
    /// </summary>
    [Serializable]
    public struct EvernoteSandbox
    {
        public EvernoteSandbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.EvernoteSandbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentEvernoteSandbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for evernote
    /// </summary>
    [Serializable]
    public struct Evernote
    {
        public Evernote(global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Evernote(
            global::Auth0.ManagementApi.CreateConnectionRequestContentEvernote value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for exact
    /// </summary>
    [Serializable]
    public struct Exact
    {
        public Exact(global::Auth0.ManagementApi.CreateConnectionRequestContentExact value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentExact Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Exact(
            global::Auth0.ManagementApi.CreateConnectionRequestContentExact value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for facebook
    /// </summary>
    [Serializable]
    public struct Facebook
    {
        public Facebook(global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Facebook(
            global::Auth0.ManagementApi.CreateConnectionRequestContentFacebook value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for fitbit
    /// </summary>
    [Serializable]
    public struct Fitbit
    {
        public Fitbit(global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Fitbit(
            global::Auth0.ManagementApi.CreateConnectionRequestContentFitbit value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for github
    /// </summary>
    [Serializable]
    public struct Github
    {
        public Github(global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Github(
            global::Auth0.ManagementApi.CreateConnectionRequestContentGitHub value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for google-apps
    /// </summary>
    [Serializable]
    public struct GoogleApps
    {
        public GoogleApps(
            global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.GoogleApps(
            global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleApps value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for google-oauth2
    /// </summary>
    [Serializable]
    public struct GoogleOauth2
    {
        public GoogleOauth2(
            global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2 value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.GoogleOauth2(
            global::Auth0.ManagementApi.CreateConnectionRequestContentGoogleOAuth2 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for instagram
    /// </summary>
    [Serializable]
    public struct Instagram
    {
        public Instagram(global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Instagram(
            global::Auth0.ManagementApi.CreateConnectionRequestContentInstagram value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for ip
    /// </summary>
    [Serializable]
    public struct Ip
    {
        public Ip(global::Auth0.ManagementApi.CreateConnectionRequestContentIp value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentIp Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Ip(
            global::Auth0.ManagementApi.CreateConnectionRequestContentIp value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for line
    /// </summary>
    [Serializable]
    public struct Line
    {
        public Line(global::Auth0.ManagementApi.CreateConnectionRequestContentLine value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentLine Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Line(
            global::Auth0.ManagementApi.CreateConnectionRequestContentLine value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for linkedin
    /// </summary>
    [Serializable]
    public struct Linkedin
    {
        public Linkedin(global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Linkedin(
            global::Auth0.ManagementApi.CreateConnectionRequestContentLinkedin value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for oauth1
    /// </summary>
    [Serializable]
    public struct Oauth1
    {
        public Oauth1(global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Oauth1(
            global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth1 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for oauth2
    /// </summary>
    [Serializable]
    public struct Oauth2
    {
        public Oauth2(global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Oauth2(
            global::Auth0.ManagementApi.CreateConnectionRequestContentOAuth2 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for office365
    /// </summary>
    [Serializable]
    public struct Office365
    {
        public Office365(global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Office365(
            global::Auth0.ManagementApi.CreateConnectionRequestContentOffice365 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for oidc
    /// </summary>
    [Serializable]
    public struct Oidc
    {
        public Oidc(global::Auth0.ManagementApi.CreateConnectionRequestContentOidc value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentOidc Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Oidc(
            global::Auth0.ManagementApi.CreateConnectionRequestContentOidc value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for okta
    /// </summary>
    [Serializable]
    public struct Okta
    {
        public Okta(global::Auth0.ManagementApi.CreateConnectionRequestContentOkta value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentOkta Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Okta(
            global::Auth0.ManagementApi.CreateConnectionRequestContentOkta value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for paypal-sandbox
    /// </summary>
    [Serializable]
    public struct PaypalSandbox
    {
        public PaypalSandbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.PaypalSandbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPaypalSandbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for paypal
    /// </summary>
    [Serializable]
    public struct Paypal
    {
        public Paypal(global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Paypal(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPaypal value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for pingfederate
    /// </summary>
    [Serializable]
    public struct Pingfederate
    {
        public Pingfederate(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Pingfederate(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPingFederate value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for planningcenter
    /// </summary>
    [Serializable]
    public struct Planningcenter
    {
        public Planningcenter(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Planningcenter(
            global::Auth0.ManagementApi.CreateConnectionRequestContentPlanningCenter value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for salesforce-community
    /// </summary>
    [Serializable]
    public struct SalesforceCommunity
    {
        public SalesforceCommunity(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.SalesforceCommunity(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceCommunity value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for salesforce-sandbox
    /// </summary>
    [Serializable]
    public struct SalesforceSandbox
    {
        public SalesforceSandbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.SalesforceSandbox(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforceSandbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for salesforce
    /// </summary>
    [Serializable]
    public struct Salesforce
    {
        public Salesforce(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Salesforce(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSalesforce value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for samlp
    /// </summary>
    [Serializable]
    public struct Samlp
    {
        public Samlp(global::Auth0.ManagementApi.CreateConnectionRequestContentSaml value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSaml Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Samlp(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSaml value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for sharepoint
    /// </summary>
    [Serializable]
    public struct Sharepoint
    {
        public Sharepoint(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Sharepoint(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSharepoint value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for shop
    /// </summary>
    [Serializable]
    public struct Shop
    {
        public Shop(global::Auth0.ManagementApi.CreateConnectionRequestContentShop value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentShop Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Shop(
            global::Auth0.ManagementApi.CreateConnectionRequestContentShop value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for shopify
    /// </summary>
    [Serializable]
    public struct Shopify
    {
        public Shopify(global::Auth0.ManagementApi.CreateConnectionRequestContentShopify value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentShopify Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Shopify(
            global::Auth0.ManagementApi.CreateConnectionRequestContentShopify value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for sms
    /// </summary>
    [Serializable]
    public struct Sms
    {
        public Sms(global::Auth0.ManagementApi.CreateConnectionRequestContentSms value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSms Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Sms(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSms value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for soundcloud
    /// </summary>
    [Serializable]
    public struct Soundcloud
    {
        public Soundcloud(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Soundcloud(
            global::Auth0.ManagementApi.CreateConnectionRequestContentSoundcloud value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for thirtysevensignals
    /// </summary>
    [Serializable]
    public struct Thirtysevensignals
    {
        public Thirtysevensignals(
            global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Thirtysevensignals(
            global::Auth0.ManagementApi.CreateConnectionRequestContentThirtySevenSignals value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for twitter
    /// </summary>
    [Serializable]
    public struct Twitter
    {
        public Twitter(global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Twitter(
            global::Auth0.ManagementApi.CreateConnectionRequestContentTwitter value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for untappd
    /// </summary>
    [Serializable]
    public struct Untappd
    {
        public Untappd(global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Untappd(
            global::Auth0.ManagementApi.CreateConnectionRequestContentUntappd value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for vkontakte
    /// </summary>
    [Serializable]
    public struct Vkontakte
    {
        public Vkontakte(global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Vkontakte(
            global::Auth0.ManagementApi.CreateConnectionRequestContentVkontakte value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for waad
    /// </summary>
    [Serializable]
    public struct Waad
    {
        public Waad(global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Waad(
            global::Auth0.ManagementApi.CreateConnectionRequestContentAzureAd value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for weibo
    /// </summary>
    [Serializable]
    public struct Weibo
    {
        public Weibo(global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Weibo(
            global::Auth0.ManagementApi.CreateConnectionRequestContentWeibo value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for windowslive
    /// </summary>
    [Serializable]
    public struct Windowslive
    {
        public Windowslive(
            global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Windowslive(
            global::Auth0.ManagementApi.CreateConnectionRequestContentWindowsLive value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for wordpress
    /// </summary>
    [Serializable]
    public struct Wordpress
    {
        public Wordpress(global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Wordpress(
            global::Auth0.ManagementApi.CreateConnectionRequestContentWordpress value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for yahoo
    /// </summary>
    [Serializable]
    public struct Yahoo
    {
        public Yahoo(global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Yahoo(
            global::Auth0.ManagementApi.CreateConnectionRequestContentYahoo value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for yandex
    /// </summary>
    [Serializable]
    public struct Yandex
    {
        public Yandex(global::Auth0.ManagementApi.CreateConnectionRequestContentYandex value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.CreateConnectionRequestContentYandex Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateConnectionRequestContent.Yandex(
            global::Auth0.ManagementApi.CreateConnectionRequestContentYandex value
        ) => new(value);
    }
}
