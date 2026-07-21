// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Diagnostics.CodeAnalysis;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(ConnectionResponseContent.JsonConverter))]
[Serializable]
public record ConnectionResponseContent
{
    [SetsRequiredMembers]
    internal ConnectionResponseContent(string type, object? value)
    {
        Strategy = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Ad"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Ad value)
    {
        Strategy = "ad";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Adfs"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Adfs value)
    {
        Strategy = "adfs";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Amazon"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Amazon value)
    {
        Strategy = "amazon";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Apple"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Apple value)
    {
        Strategy = "apple";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Dropbox"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Dropbox value)
    {
        Strategy = "dropbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Bitbucket"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Bitbucket value)
    {
        Strategy = "bitbucket";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Auth0Oidc"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Auth0Oidc value)
    {
        Strategy = "auth0-oidc";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Auth0"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Auth0 value)
    {
        Strategy = "auth0";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Baidu"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Baidu value)
    {
        Strategy = "baidu";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Bitly"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Bitly value)
    {
        Strategy = "bitly";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Box"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Box value)
    {
        Strategy = "box";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Custom"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Custom value)
    {
        Strategy = "custom";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Daccount"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Daccount value)
    {
        Strategy = "daccount";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Dwolla"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Dwolla value)
    {
        Strategy = "dwolla";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Email"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Email value)
    {
        Strategy = "email";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.EvernoteSandbox"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.EvernoteSandbox value)
    {
        Strategy = "evernote-sandbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Evernote"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Evernote value)
    {
        Strategy = "evernote";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Exact"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Exact value)
    {
        Strategy = "exact";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Facebook"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Facebook value)
    {
        Strategy = "facebook";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Fitbit"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Fitbit value)
    {
        Strategy = "fitbit";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Github"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Github value)
    {
        Strategy = "github";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.GoogleApps"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.GoogleApps value)
    {
        Strategy = "google-apps";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.GoogleOauth2"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.GoogleOauth2 value)
    {
        Strategy = "google-oauth2";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Instagram"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Instagram value)
    {
        Strategy = "instagram";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Ip"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Ip value)
    {
        Strategy = "ip";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Line"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Line value)
    {
        Strategy = "line";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Linkedin"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Linkedin value)
    {
        Strategy = "linkedin";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Oauth1"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Oauth1 value)
    {
        Strategy = "oauth1";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Oauth2"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Oauth2 value)
    {
        Strategy = "oauth2";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Office365"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Office365 value)
    {
        Strategy = "office365";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Oidc"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Oidc value)
    {
        Strategy = "oidc";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Okta"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Okta value)
    {
        Strategy = "okta";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Paypal"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Paypal value)
    {
        Strategy = "paypal";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.PaypalSandbox"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.PaypalSandbox value)
    {
        Strategy = "paypal-sandbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Pingfederate"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Pingfederate value)
    {
        Strategy = "pingfederate";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Planningcenter"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Planningcenter value)
    {
        Strategy = "planningcenter";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.SalesforceCommunity"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.SalesforceCommunity value)
    {
        Strategy = "salesforce-community";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.SalesforceSandbox"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.SalesforceSandbox value)
    {
        Strategy = "salesforce-sandbox";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Salesforce"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Salesforce value)
    {
        Strategy = "salesforce";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Samlp"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Samlp value)
    {
        Strategy = "samlp";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Sharepoint"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Sharepoint value)
    {
        Strategy = "sharepoint";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Shopify"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Shopify value)
    {
        Strategy = "shopify";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Shop"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Shop value)
    {
        Strategy = "shop";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Sms"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Sms value)
    {
        Strategy = "sms";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Soundcloud"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Soundcloud value)
    {
        Strategy = "soundcloud";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Thirtysevensignals"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Thirtysevensignals value)
    {
        Strategy = "thirtysevensignals";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Twitter"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Twitter value)
    {
        Strategy = "twitter";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Untappd"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Untappd value)
    {
        Strategy = "untappd";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Vkontakte"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Vkontakte value)
    {
        Strategy = "vkontakte";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Waad"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Waad value)
    {
        Strategy = "waad";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Weibo"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Weibo value)
    {
        Strategy = "weibo";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Windowslive"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Windowslive value)
    {
        Strategy = "windowslive";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Wordpress"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Wordpress value)
    {
        Strategy = "wordpress";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Yahoo"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Yahoo value)
    {
        Strategy = "yahoo";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ConnectionResponseContent with <see cref="ConnectionResponseContent.Yandex"/>.
    /// </summary>
    public ConnectionResponseContent(ConnectionResponseContent.Yandex value)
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
    [JsonPropertyName("authentication")]
    public ConnectionAuthenticationPurpose? Authentication { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [Optional]
    [JsonPropertyName("realms")]
    public IEnumerable<string>? Realms { get; set; }

    [JsonPropertyName("display_name")]
    public required string DisplayName { get; set; }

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
    /// Returns true if <see cref="Strategy"/> is "dropbox"
    /// </summary>
    public bool IsDropbox => Strategy == "dropbox";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "bitbucket"
    /// </summary>
    public bool IsBitbucket => Strategy == "bitbucket";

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
    /// Returns true if <see cref="Strategy"/> is "paypal"
    /// </summary>
    public bool IsPaypal => Strategy == "paypal";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "paypal-sandbox"
    /// </summary>
    public bool IsPaypalSandbox => Strategy == "paypal-sandbox";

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
    /// Returns true if <see cref="Strategy"/> is "shopify"
    /// </summary>
    public bool IsShopify => Strategy == "shopify";

    /// <summary>
    /// Returns true if <see cref="Strategy"/> is "shop"
    /// </summary>
    public bool IsShop => Strategy == "shop";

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
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAd"/> if <see cref="Strategy"/> is 'ad', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'ad'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentAd AsAd() =>
        IsAd
            ? (global::Auth0.ManagementApi.ConnectionResponseContentAd)Value!
            : throw new global::System.Exception("ConnectionResponseContent.Strategy is not 'ad'");

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAdfs"/> if <see cref="Strategy"/> is 'adfs', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'adfs'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentAdfs AsAdfs() =>
        IsAdfs
            ? (global::Auth0.ManagementApi.ConnectionResponseContentAdfs)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'adfs'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAmazon"/> if <see cref="Strategy"/> is 'amazon', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'amazon'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentAmazon AsAmazon() =>
        IsAmazon
            ? (global::Auth0.ManagementApi.ConnectionResponseContentAmazon)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'amazon'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentApple"/> if <see cref="Strategy"/> is 'apple', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'apple'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentApple AsApple() =>
        IsApple
            ? (global::Auth0.ManagementApi.ConnectionResponseContentApple)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'apple'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentDropbox"/> if <see cref="Strategy"/> is 'dropbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'dropbox'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentDropbox AsDropbox() =>
        IsDropbox
            ? (global::Auth0.ManagementApi.ConnectionResponseContentDropbox)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'dropbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBitbucket"/> if <see cref="Strategy"/> is 'bitbucket', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'bitbucket'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentBitbucket AsBitbucket() =>
        IsBitbucket
            ? (global::Auth0.ManagementApi.ConnectionResponseContentBitbucket)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'bitbucket'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc"/> if <see cref="Strategy"/> is 'auth0-oidc', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'auth0-oidc'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc AsAuth0Oidc() =>
        IsAuth0Oidc
            ? (global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'auth0-oidc'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAuth0"/> if <see cref="Strategy"/> is 'auth0', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'auth0'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentAuth0 AsAuth0() =>
        IsAuth0
            ? (global::Auth0.ManagementApi.ConnectionResponseContentAuth0)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'auth0'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBaidu"/> if <see cref="Strategy"/> is 'baidu', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'baidu'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentBaidu AsBaidu() =>
        IsBaidu
            ? (global::Auth0.ManagementApi.ConnectionResponseContentBaidu)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'baidu'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBitly"/> if <see cref="Strategy"/> is 'bitly', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'bitly'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentBitly AsBitly() =>
        IsBitly
            ? (global::Auth0.ManagementApi.ConnectionResponseContentBitly)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'bitly'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBox"/> if <see cref="Strategy"/> is 'box', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'box'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentBox AsBox() =>
        IsBox
            ? (global::Auth0.ManagementApi.ConnectionResponseContentBox)Value!
            : throw new global::System.Exception("ConnectionResponseContent.Strategy is not 'box'");

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentCustom"/> if <see cref="Strategy"/> is 'custom', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'custom'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentCustom AsCustom() =>
        IsCustom
            ? (global::Auth0.ManagementApi.ConnectionResponseContentCustom)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'custom'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentDaccount"/> if <see cref="Strategy"/> is 'daccount', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'daccount'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentDaccount AsDaccount() =>
        IsDaccount
            ? (global::Auth0.ManagementApi.ConnectionResponseContentDaccount)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'daccount'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentDwolla"/> if <see cref="Strategy"/> is 'dwolla', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'dwolla'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentDwolla AsDwolla() =>
        IsDwolla
            ? (global::Auth0.ManagementApi.ConnectionResponseContentDwolla)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'dwolla'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentEmail"/> if <see cref="Strategy"/> is 'email', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'email'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentEmail AsEmail() =>
        IsEmail
            ? (global::Auth0.ManagementApi.ConnectionResponseContentEmail)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'email'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox"/> if <see cref="Strategy"/> is 'evernote-sandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'evernote-sandbox'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox AsEvernoteSandbox() =>
        IsEvernoteSandbox
            ? (global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'evernote-sandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentEvernote"/> if <see cref="Strategy"/> is 'evernote', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'evernote'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentEvernote AsEvernote() =>
        IsEvernote
            ? (global::Auth0.ManagementApi.ConnectionResponseContentEvernote)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'evernote'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentExact"/> if <see cref="Strategy"/> is 'exact', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'exact'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentExact AsExact() =>
        IsExact
            ? (global::Auth0.ManagementApi.ConnectionResponseContentExact)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'exact'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentFacebook"/> if <see cref="Strategy"/> is 'facebook', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'facebook'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentFacebook AsFacebook() =>
        IsFacebook
            ? (global::Auth0.ManagementApi.ConnectionResponseContentFacebook)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'facebook'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentFitbit"/> if <see cref="Strategy"/> is 'fitbit', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'fitbit'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentFitbit AsFitbit() =>
        IsFitbit
            ? (global::Auth0.ManagementApi.ConnectionResponseContentFitbit)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'fitbit'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentGitHub"/> if <see cref="Strategy"/> is 'github', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'github'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentGitHub AsGithub() =>
        IsGithub
            ? (global::Auth0.ManagementApi.ConnectionResponseContentGitHub)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'github'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps"/> if <see cref="Strategy"/> is 'google-apps', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'google-apps'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps AsGoogleApps() =>
        IsGoogleApps
            ? (global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'google-apps'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2"/> if <see cref="Strategy"/> is 'google-oauth2', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'google-oauth2'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2 AsGoogleOauth2() =>
        IsGoogleOauth2
            ? (global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'google-oauth2'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentInstagram"/> if <see cref="Strategy"/> is 'instagram', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'instagram'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentInstagram AsInstagram() =>
        IsInstagram
            ? (global::Auth0.ManagementApi.ConnectionResponseContentInstagram)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'instagram'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentIp"/> if <see cref="Strategy"/> is 'ip', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'ip'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentIp AsIp() =>
        IsIp
            ? (global::Auth0.ManagementApi.ConnectionResponseContentIp)Value!
            : throw new global::System.Exception("ConnectionResponseContent.Strategy is not 'ip'");

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentLine"/> if <see cref="Strategy"/> is 'line', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'line'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentLine AsLine() =>
        IsLine
            ? (global::Auth0.ManagementApi.ConnectionResponseContentLine)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'line'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentLinkedin"/> if <see cref="Strategy"/> is 'linkedin', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'linkedin'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentLinkedin AsLinkedin() =>
        IsLinkedin
            ? (global::Auth0.ManagementApi.ConnectionResponseContentLinkedin)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'linkedin'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOAuth1"/> if <see cref="Strategy"/> is 'oauth1', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'oauth1'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentOAuth1 AsOauth1() =>
        IsOauth1
            ? (global::Auth0.ManagementApi.ConnectionResponseContentOAuth1)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'oauth1'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOAuth2"/> if <see cref="Strategy"/> is 'oauth2', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'oauth2'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentOAuth2 AsOauth2() =>
        IsOauth2
            ? (global::Auth0.ManagementApi.ConnectionResponseContentOAuth2)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'oauth2'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOffice365"/> if <see cref="Strategy"/> is 'office365', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'office365'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentOffice365 AsOffice365() =>
        IsOffice365
            ? (global::Auth0.ManagementApi.ConnectionResponseContentOffice365)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'office365'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOidc"/> if <see cref="Strategy"/> is 'oidc', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'oidc'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentOidc AsOidc() =>
        IsOidc
            ? (global::Auth0.ManagementApi.ConnectionResponseContentOidc)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'oidc'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOkta"/> if <see cref="Strategy"/> is 'okta', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'okta'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentOkta AsOkta() =>
        IsOkta
            ? (global::Auth0.ManagementApi.ConnectionResponseContentOkta)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'okta'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPaypal"/> if <see cref="Strategy"/> is 'paypal', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'paypal'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentPaypal AsPaypal() =>
        IsPaypal
            ? (global::Auth0.ManagementApi.ConnectionResponseContentPaypal)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'paypal'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox"/> if <see cref="Strategy"/> is 'paypal-sandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'paypal-sandbox'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox AsPaypalSandbox() =>
        IsPaypalSandbox
            ? (global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'paypal-sandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPingFederate"/> if <see cref="Strategy"/> is 'pingfederate', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'pingfederate'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentPingFederate AsPingfederate() =>
        IsPingfederate
            ? (global::Auth0.ManagementApi.ConnectionResponseContentPingFederate)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'pingfederate'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter"/> if <see cref="Strategy"/> is 'planningcenter', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'planningcenter'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter AsPlanningcenter() =>
        IsPlanningcenter
            ? (global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'planningcenter'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity"/> if <see cref="Strategy"/> is 'salesforce-community', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'salesforce-community'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity AsSalesforceCommunity() =>
        IsSalesforceCommunity
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'salesforce-community'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox"/> if <see cref="Strategy"/> is 'salesforce-sandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'salesforce-sandbox'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox AsSalesforceSandbox() =>
        IsSalesforceSandbox
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'salesforce-sandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSalesforce"/> if <see cref="Strategy"/> is 'salesforce', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'salesforce'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSalesforce AsSalesforce() =>
        IsSalesforce
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSalesforce)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'salesforce'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSaml"/> if <see cref="Strategy"/> is 'samlp', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'samlp'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSaml AsSamlp() =>
        IsSamlp
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSaml)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'samlp'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSharepoint"/> if <see cref="Strategy"/> is 'sharepoint', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'sharepoint'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSharepoint AsSharepoint() =>
        IsSharepoint
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSharepoint)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'sharepoint'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentShopify"/> if <see cref="Strategy"/> is 'shopify', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'shopify'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentShopify AsShopify() =>
        IsShopify
            ? (global::Auth0.ManagementApi.ConnectionResponseContentShopify)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'shopify'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentShop"/> if <see cref="Strategy"/> is 'shop', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'shop'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentShop AsShop() =>
        IsShop
            ? (global::Auth0.ManagementApi.ConnectionResponseContentShop)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'shop'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSms"/> if <see cref="Strategy"/> is 'sms', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'sms'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSms AsSms() =>
        IsSms
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSms)Value!
            : throw new global::System.Exception("ConnectionResponseContent.Strategy is not 'sms'");

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud"/> if <see cref="Strategy"/> is 'soundcloud', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'soundcloud'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud AsSoundcloud() =>
        IsSoundcloud
            ? (global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'soundcloud'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals"/> if <see cref="Strategy"/> is 'thirtysevensignals', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'thirtysevensignals'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals AsThirtysevensignals() =>
        IsThirtysevensignals
            ? (global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'thirtysevensignals'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentTwitter"/> if <see cref="Strategy"/> is 'twitter', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'twitter'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentTwitter AsTwitter() =>
        IsTwitter
            ? (global::Auth0.ManagementApi.ConnectionResponseContentTwitter)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'twitter'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentUntappd"/> if <see cref="Strategy"/> is 'untappd', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'untappd'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentUntappd AsUntappd() =>
        IsUntappd
            ? (global::Auth0.ManagementApi.ConnectionResponseContentUntappd)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'untappd'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentVkontakte"/> if <see cref="Strategy"/> is 'vkontakte', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'vkontakte'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentVkontakte AsVkontakte() =>
        IsVkontakte
            ? (global::Auth0.ManagementApi.ConnectionResponseContentVkontakte)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'vkontakte'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAzureAd"/> if <see cref="Strategy"/> is 'waad', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'waad'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentAzureAd AsWaad() =>
        IsWaad
            ? (global::Auth0.ManagementApi.ConnectionResponseContentAzureAd)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'waad'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentWeibo"/> if <see cref="Strategy"/> is 'weibo', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'weibo'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentWeibo AsWeibo() =>
        IsWeibo
            ? (global::Auth0.ManagementApi.ConnectionResponseContentWeibo)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'weibo'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive"/> if <see cref="Strategy"/> is 'windowslive', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'windowslive'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive AsWindowslive() =>
        IsWindowslive
            ? (global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'windowslive'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentWordpress"/> if <see cref="Strategy"/> is 'wordpress', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'wordpress'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentWordpress AsWordpress() =>
        IsWordpress
            ? (global::Auth0.ManagementApi.ConnectionResponseContentWordpress)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'wordpress'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentYahoo"/> if <see cref="Strategy"/> is 'yahoo', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'yahoo'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentYahoo AsYahoo() =>
        IsYahoo
            ? (global::Auth0.ManagementApi.ConnectionResponseContentYahoo)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'yahoo'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentYandex"/> if <see cref="Strategy"/> is 'yandex', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Strategy"/> is not 'yandex'.</exception>
    public global::Auth0.ManagementApi.ConnectionResponseContentYandex AsYandex() =>
        IsYandex
            ? (global::Auth0.ManagementApi.ConnectionResponseContentYandex)Value!
            : throw new global::System.Exception(
                "ConnectionResponseContent.Strategy is not 'yandex'"
            );

    public T Match<T>(
        Func<global::Auth0.ManagementApi.ConnectionResponseContentAd, T> onAd,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentAdfs, T> onAdfs,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentAmazon, T> onAmazon,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentApple, T> onApple,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentDropbox, T> onDropbox,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentBitbucket, T> onBitbucket,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc, T> onAuth0Oidc,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentAuth0, T> onAuth0,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentBaidu, T> onBaidu,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentBitly, T> onBitly,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentBox, T> onBox,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentCustom, T> onCustom,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentDaccount, T> onDaccount,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentDwolla, T> onDwolla,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentEmail, T> onEmail,
        Func<
            global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox,
            T
        > onEvernoteSandbox,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentEvernote, T> onEvernote,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentExact, T> onExact,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentFacebook, T> onFacebook,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentFitbit, T> onFitbit,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentGitHub, T> onGithub,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps, T> onGoogleApps,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2, T> onGoogleOauth2,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentInstagram, T> onInstagram,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentIp, T> onIp,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentLine, T> onLine,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentLinkedin, T> onLinkedin,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentOAuth1, T> onOauth1,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentOAuth2, T> onOauth2,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentOffice365, T> onOffice365,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentOidc, T> onOidc,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentOkta, T> onOkta,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentPaypal, T> onPaypal,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox, T> onPaypalSandbox,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentPingFederate, T> onPingfederate,
        Func<
            global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter,
            T
        > onPlanningcenter,
        Func<
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity,
            T
        > onSalesforceCommunity,
        Func<
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox,
            T
        > onSalesforceSandbox,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentSalesforce, T> onSalesforce,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentSaml, T> onSamlp,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentSharepoint, T> onSharepoint,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentShopify, T> onShopify,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentShop, T> onShop,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentSms, T> onSms,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud, T> onSoundcloud,
        Func<
            global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals,
            T
        > onThirtysevensignals,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentTwitter, T> onTwitter,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentUntappd, T> onUntappd,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentVkontakte, T> onVkontakte,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentAzureAd, T> onWaad,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentWeibo, T> onWeibo,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive, T> onWindowslive,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentWordpress, T> onWordpress,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentYahoo, T> onYahoo,
        Func<global::Auth0.ManagementApi.ConnectionResponseContentYandex, T> onYandex,
        Func<string, object?, T> onUnknown_
    )
    {
        return Strategy switch
        {
            "ad" => onAd(AsAd()),
            "adfs" => onAdfs(AsAdfs()),
            "amazon" => onAmazon(AsAmazon()),
            "apple" => onApple(AsApple()),
            "dropbox" => onDropbox(AsDropbox()),
            "bitbucket" => onBitbucket(AsBitbucket()),
            "auth0-oidc" => onAuth0Oidc(AsAuth0Oidc()),
            "auth0" => onAuth0(AsAuth0()),
            "baidu" => onBaidu(AsBaidu()),
            "bitly" => onBitly(AsBitly()),
            "box" => onBox(AsBox()),
            "custom" => onCustom(AsCustom()),
            "daccount" => onDaccount(AsDaccount()),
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
            "paypal" => onPaypal(AsPaypal()),
            "paypal-sandbox" => onPaypalSandbox(AsPaypalSandbox()),
            "pingfederate" => onPingfederate(AsPingfederate()),
            "planningcenter" => onPlanningcenter(AsPlanningcenter()),
            "salesforce-community" => onSalesforceCommunity(AsSalesforceCommunity()),
            "salesforce-sandbox" => onSalesforceSandbox(AsSalesforceSandbox()),
            "salesforce" => onSalesforce(AsSalesforce()),
            "samlp" => onSamlp(AsSamlp()),
            "sharepoint" => onSharepoint(AsSharepoint()),
            "shopify" => onShopify(AsShopify()),
            "shop" => onShop(AsShop()),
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
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentAd> onAd,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentAdfs> onAdfs,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentAmazon> onAmazon,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentApple> onApple,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentDropbox> onDropbox,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentBitbucket> onBitbucket,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc> onAuth0Oidc,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentAuth0> onAuth0,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentBaidu> onBaidu,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentBitly> onBitly,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentBox> onBox,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentCustom> onCustom,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentDaccount> onDaccount,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentDwolla> onDwolla,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentEmail> onEmail,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox> onEvernoteSandbox,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentEvernote> onEvernote,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentExact> onExact,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentFacebook> onFacebook,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentFitbit> onFitbit,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentGitHub> onGithub,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps> onGoogleApps,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2> onGoogleOauth2,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentInstagram> onInstagram,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentIp> onIp,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentLine> onLine,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentLinkedin> onLinkedin,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentOAuth1> onOauth1,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentOAuth2> onOauth2,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentOffice365> onOffice365,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentOidc> onOidc,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentOkta> onOkta,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentPaypal> onPaypal,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox> onPaypalSandbox,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentPingFederate> onPingfederate,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter> onPlanningcenter,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity> onSalesforceCommunity,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox> onSalesforceSandbox,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSalesforce> onSalesforce,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSaml> onSamlp,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSharepoint> onSharepoint,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentShopify> onShopify,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentShop> onShop,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSms> onSms,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud> onSoundcloud,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals> onThirtysevensignals,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentTwitter> onTwitter,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentUntappd> onUntappd,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentVkontakte> onVkontakte,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentAzureAd> onWaad,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentWeibo> onWeibo,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive> onWindowslive,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentWordpress> onWordpress,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentYahoo> onYahoo,
        global::System.Action<global::Auth0.ManagementApi.ConnectionResponseContentYandex> onYandex,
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
            case "dropbox":
                onDropbox(AsDropbox());
                break;
            case "bitbucket":
                onBitbucket(AsBitbucket());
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
            case "paypal":
                onPaypal(AsPaypal());
                break;
            case "paypal-sandbox":
                onPaypalSandbox(AsPaypalSandbox());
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
            case "shopify":
                onShopify(AsShopify());
                break;
            case "shop":
                onShop(AsShop());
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
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAd"/> and returns true if successful.
    /// </summary>
    public bool TryAsAd(out global::Auth0.ManagementApi.ConnectionResponseContentAd? value)
    {
        if (Strategy == "ad")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentAd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAdfs"/> and returns true if successful.
    /// </summary>
    public bool TryAsAdfs(out global::Auth0.ManagementApi.ConnectionResponseContentAdfs? value)
    {
        if (Strategy == "adfs")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentAdfs)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAmazon"/> and returns true if successful.
    /// </summary>
    public bool TryAsAmazon(out global::Auth0.ManagementApi.ConnectionResponseContentAmazon? value)
    {
        if (Strategy == "amazon")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentAmazon)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentApple"/> and returns true if successful.
    /// </summary>
    public bool TryAsApple(out global::Auth0.ManagementApi.ConnectionResponseContentApple? value)
    {
        if (Strategy == "apple")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentApple)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentDropbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsDropbox(
        out global::Auth0.ManagementApi.ConnectionResponseContentDropbox? value
    )
    {
        if (Strategy == "dropbox")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentDropbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBitbucket"/> and returns true if successful.
    /// </summary>
    public bool TryAsBitbucket(
        out global::Auth0.ManagementApi.ConnectionResponseContentBitbucket? value
    )
    {
        if (Strategy == "bitbucket")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentBitbucket)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc"/> and returns true if successful.
    /// </summary>
    public bool TryAsAuth0Oidc(
        out global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc? value
    )
    {
        if (Strategy == "auth0-oidc")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAuth0"/> and returns true if successful.
    /// </summary>
    public bool TryAsAuth0(out global::Auth0.ManagementApi.ConnectionResponseContentAuth0? value)
    {
        if (Strategy == "auth0")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentAuth0)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBaidu"/> and returns true if successful.
    /// </summary>
    public bool TryAsBaidu(out global::Auth0.ManagementApi.ConnectionResponseContentBaidu? value)
    {
        if (Strategy == "baidu")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentBaidu)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBitly"/> and returns true if successful.
    /// </summary>
    public bool TryAsBitly(out global::Auth0.ManagementApi.ConnectionResponseContentBitly? value)
    {
        if (Strategy == "bitly")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentBitly)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentBox"/> and returns true if successful.
    /// </summary>
    public bool TryAsBox(out global::Auth0.ManagementApi.ConnectionResponseContentBox? value)
    {
        if (Strategy == "box")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentBox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentCustom"/> and returns true if successful.
    /// </summary>
    public bool TryAsCustom(out global::Auth0.ManagementApi.ConnectionResponseContentCustom? value)
    {
        if (Strategy == "custom")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentCustom)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentDaccount"/> and returns true if successful.
    /// </summary>
    public bool TryAsDaccount(
        out global::Auth0.ManagementApi.ConnectionResponseContentDaccount? value
    )
    {
        if (Strategy == "daccount")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentDaccount)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentDwolla"/> and returns true if successful.
    /// </summary>
    public bool TryAsDwolla(out global::Auth0.ManagementApi.ConnectionResponseContentDwolla? value)
    {
        if (Strategy == "dwolla")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentDwolla)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentEmail"/> and returns true if successful.
    /// </summary>
    public bool TryAsEmail(out global::Auth0.ManagementApi.ConnectionResponseContentEmail? value)
    {
        if (Strategy == "email")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentEmail)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsEvernoteSandbox(
        out global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox? value
    )
    {
        if (Strategy == "evernote-sandbox")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentEvernote"/> and returns true if successful.
    /// </summary>
    public bool TryAsEvernote(
        out global::Auth0.ManagementApi.ConnectionResponseContentEvernote? value
    )
    {
        if (Strategy == "evernote")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentEvernote)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentExact"/> and returns true if successful.
    /// </summary>
    public bool TryAsExact(out global::Auth0.ManagementApi.ConnectionResponseContentExact? value)
    {
        if (Strategy == "exact")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentExact)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentFacebook"/> and returns true if successful.
    /// </summary>
    public bool TryAsFacebook(
        out global::Auth0.ManagementApi.ConnectionResponseContentFacebook? value
    )
    {
        if (Strategy == "facebook")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentFacebook)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentFitbit"/> and returns true if successful.
    /// </summary>
    public bool TryAsFitbit(out global::Auth0.ManagementApi.ConnectionResponseContentFitbit? value)
    {
        if (Strategy == "fitbit")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentFitbit)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentGitHub"/> and returns true if successful.
    /// </summary>
    public bool TryAsGithub(out global::Auth0.ManagementApi.ConnectionResponseContentGitHub? value)
    {
        if (Strategy == "github")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentGitHub)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps"/> and returns true if successful.
    /// </summary>
    public bool TryAsGoogleApps(
        out global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps? value
    )
    {
        if (Strategy == "google-apps")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2"/> and returns true if successful.
    /// </summary>
    public bool TryAsGoogleOauth2(
        out global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2? value
    )
    {
        if (Strategy == "google-oauth2")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentInstagram"/> and returns true if successful.
    /// </summary>
    public bool TryAsInstagram(
        out global::Auth0.ManagementApi.ConnectionResponseContentInstagram? value
    )
    {
        if (Strategy == "instagram")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentInstagram)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentIp"/> and returns true if successful.
    /// </summary>
    public bool TryAsIp(out global::Auth0.ManagementApi.ConnectionResponseContentIp? value)
    {
        if (Strategy == "ip")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentIp)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentLine"/> and returns true if successful.
    /// </summary>
    public bool TryAsLine(out global::Auth0.ManagementApi.ConnectionResponseContentLine? value)
    {
        if (Strategy == "line")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentLine)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentLinkedin"/> and returns true if successful.
    /// </summary>
    public bool TryAsLinkedin(
        out global::Auth0.ManagementApi.ConnectionResponseContentLinkedin? value
    )
    {
        if (Strategy == "linkedin")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentLinkedin)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOAuth1"/> and returns true if successful.
    /// </summary>
    public bool TryAsOauth1(out global::Auth0.ManagementApi.ConnectionResponseContentOAuth1? value)
    {
        if (Strategy == "oauth1")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentOAuth1)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOAuth2"/> and returns true if successful.
    /// </summary>
    public bool TryAsOauth2(out global::Auth0.ManagementApi.ConnectionResponseContentOAuth2? value)
    {
        if (Strategy == "oauth2")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentOAuth2)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOffice365"/> and returns true if successful.
    /// </summary>
    public bool TryAsOffice365(
        out global::Auth0.ManagementApi.ConnectionResponseContentOffice365? value
    )
    {
        if (Strategy == "office365")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentOffice365)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOidc"/> and returns true if successful.
    /// </summary>
    public bool TryAsOidc(out global::Auth0.ManagementApi.ConnectionResponseContentOidc? value)
    {
        if (Strategy == "oidc")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentOidc)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentOkta"/> and returns true if successful.
    /// </summary>
    public bool TryAsOkta(out global::Auth0.ManagementApi.ConnectionResponseContentOkta? value)
    {
        if (Strategy == "okta")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentOkta)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPaypal"/> and returns true if successful.
    /// </summary>
    public bool TryAsPaypal(out global::Auth0.ManagementApi.ConnectionResponseContentPaypal? value)
    {
        if (Strategy == "paypal")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentPaypal)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsPaypalSandbox(
        out global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox? value
    )
    {
        if (Strategy == "paypal-sandbox")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPingFederate"/> and returns true if successful.
    /// </summary>
    public bool TryAsPingfederate(
        out global::Auth0.ManagementApi.ConnectionResponseContentPingFederate? value
    )
    {
        if (Strategy == "pingfederate")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentPingFederate)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter"/> and returns true if successful.
    /// </summary>
    public bool TryAsPlanningcenter(
        out global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter? value
    )
    {
        if (Strategy == "planningcenter")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity"/> and returns true if successful.
    /// </summary>
    public bool TryAsSalesforceCommunity(
        out global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity? value
    )
    {
        if (Strategy == "salesforce-community")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryAsSalesforceSandbox(
        out global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox? value
    )
    {
        if (Strategy == "salesforce-sandbox")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSalesforce"/> and returns true if successful.
    /// </summary>
    public bool TryAsSalesforce(
        out global::Auth0.ManagementApi.ConnectionResponseContentSalesforce? value
    )
    {
        if (Strategy == "salesforce")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSalesforce)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSaml"/> and returns true if successful.
    /// </summary>
    public bool TryAsSamlp(out global::Auth0.ManagementApi.ConnectionResponseContentSaml? value)
    {
        if (Strategy == "samlp")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSaml)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSharepoint"/> and returns true if successful.
    /// </summary>
    public bool TryAsSharepoint(
        out global::Auth0.ManagementApi.ConnectionResponseContentSharepoint? value
    )
    {
        if (Strategy == "sharepoint")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSharepoint)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentShopify"/> and returns true if successful.
    /// </summary>
    public bool TryAsShopify(
        out global::Auth0.ManagementApi.ConnectionResponseContentShopify? value
    )
    {
        if (Strategy == "shopify")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentShopify)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentShop"/> and returns true if successful.
    /// </summary>
    public bool TryAsShop(out global::Auth0.ManagementApi.ConnectionResponseContentShop? value)
    {
        if (Strategy == "shop")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentShop)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSms"/> and returns true if successful.
    /// </summary>
    public bool TryAsSms(out global::Auth0.ManagementApi.ConnectionResponseContentSms? value)
    {
        if (Strategy == "sms")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSms)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud"/> and returns true if successful.
    /// </summary>
    public bool TryAsSoundcloud(
        out global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud? value
    )
    {
        if (Strategy == "soundcloud")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals"/> and returns true if successful.
    /// </summary>
    public bool TryAsThirtysevensignals(
        out global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals? value
    )
    {
        if (Strategy == "thirtysevensignals")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentTwitter"/> and returns true if successful.
    /// </summary>
    public bool TryAsTwitter(
        out global::Auth0.ManagementApi.ConnectionResponseContentTwitter? value
    )
    {
        if (Strategy == "twitter")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentTwitter)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentUntappd"/> and returns true if successful.
    /// </summary>
    public bool TryAsUntappd(
        out global::Auth0.ManagementApi.ConnectionResponseContentUntappd? value
    )
    {
        if (Strategy == "untappd")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentUntappd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentVkontakte"/> and returns true if successful.
    /// </summary>
    public bool TryAsVkontakte(
        out global::Auth0.ManagementApi.ConnectionResponseContentVkontakte? value
    )
    {
        if (Strategy == "vkontakte")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentVkontakte)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentAzureAd"/> and returns true if successful.
    /// </summary>
    public bool TryAsWaad(out global::Auth0.ManagementApi.ConnectionResponseContentAzureAd? value)
    {
        if (Strategy == "waad")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentAzureAd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentWeibo"/> and returns true if successful.
    /// </summary>
    public bool TryAsWeibo(out global::Auth0.ManagementApi.ConnectionResponseContentWeibo? value)
    {
        if (Strategy == "weibo")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentWeibo)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive"/> and returns true if successful.
    /// </summary>
    public bool TryAsWindowslive(
        out global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive? value
    )
    {
        if (Strategy == "windowslive")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentWordpress"/> and returns true if successful.
    /// </summary>
    public bool TryAsWordpress(
        out global::Auth0.ManagementApi.ConnectionResponseContentWordpress? value
    )
    {
        if (Strategy == "wordpress")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentWordpress)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentYahoo"/> and returns true if successful.
    /// </summary>
    public bool TryAsYahoo(out global::Auth0.ManagementApi.ConnectionResponseContentYahoo? value)
    {
        if (Strategy == "yahoo")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentYahoo)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::Auth0.ManagementApi.ConnectionResponseContentYandex"/> and returns true if successful.
    /// </summary>
    public bool TryAsYandex(out global::Auth0.ManagementApi.ConnectionResponseContentYandex? value)
    {
        if (Strategy == "yandex")
        {
            value = (global::Auth0.ManagementApi.ConnectionResponseContentYandex)Value!;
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
        [JsonPropertyName("authentication")]
        public ConnectionAuthenticationPurpose? Authentication { get; set; }

        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [Optional]
        [JsonPropertyName("realms")]
        public IEnumerable<string>? Realms { get; set; }

        [JsonPropertyName("display_name")]
        public required string DisplayName { get; set; }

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
    internal sealed class JsonConverter : JsonConverter<ConnectionResponseContent>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(ConnectionResponseContent).IsAssignableFrom(typeToConvert);

        public override ConnectionResponseContent Read(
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
            jsonObject?.Remove("authentication");
            jsonObject?.Remove("id");
            jsonObject?.Remove("realms");
            jsonObject?.Remove("name");
            jsonObject?.Remove("enabled_clients");
            jsonObject?.Remove("is_domain_connection");
            jsonObject?.Remove("metadata");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "ad" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentAd?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentAd"
                        ),
                "adfs" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentAdfs?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentAdfs"
                        ),
                "amazon" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentAmazon?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentAmazon"
                        ),
                "apple" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentApple?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentApple"
                        ),
                "dropbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentDropbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentDropbox"
                        ),
                "bitbucket" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentBitbucket?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentBitbucket"
                        ),
                "auth0-oidc" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc"
                        ),
                "auth0" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentAuth0?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentAuth0"
                        ),
                "baidu" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentBaidu?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentBaidu"
                        ),
                "bitly" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentBitly?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentBitly"
                        ),
                "box" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentBox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentBox"
                        ),
                "custom" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentCustom?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentCustom"
                        ),
                "daccount" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentDaccount?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentDaccount"
                        ),
                "dwolla" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentDwolla?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentDwolla"
                        ),
                "email" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentEmail?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentEmail"
                        ),
                "evernote-sandbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox"
                        ),
                "evernote" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentEvernote?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentEvernote"
                        ),
                "exact" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentExact?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentExact"
                        ),
                "facebook" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentFacebook?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentFacebook"
                        ),
                "fitbit" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentFitbit?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentFitbit"
                        ),
                "github" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentGitHub?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentGitHub"
                        ),
                "google-apps" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps"
                        ),
                "google-oauth2" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2"
                        ),
                "instagram" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentInstagram?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentInstagram"
                        ),
                "ip" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentIp?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentIp"
                        ),
                "line" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentLine?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentLine"
                        ),
                "linkedin" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentLinkedin?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentLinkedin"
                        ),
                "oauth1" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentOAuth1?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentOAuth1"
                        ),
                "oauth2" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentOAuth2?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentOAuth2"
                        ),
                "office365" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentOffice365?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentOffice365"
                        ),
                "oidc" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentOidc?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentOidc"
                        ),
                "okta" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentOkta?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentOkta"
                        ),
                "paypal" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentPaypal?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentPaypal"
                        ),
                "paypal-sandbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox"
                        ),
                "pingfederate" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentPingFederate?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentPingFederate"
                        ),
                "planningcenter" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter"
                        ),
                "salesforce-community" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity"
                        ),
                "salesforce-sandbox" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox"
                        ),
                "salesforce" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSalesforce?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSalesforce"
                        ),
                "samlp" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSaml?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSaml"
                        ),
                "sharepoint" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSharepoint?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSharepoint"
                        ),
                "shopify" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentShopify?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentShopify"
                        ),
                "shop" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentShop?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentShop"
                        ),
                "sms" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSms?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSms"
                        ),
                "soundcloud" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud"
                        ),
                "thirtysevensignals" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals"
                        ),
                "twitter" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentTwitter?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentTwitter"
                        ),
                "untappd" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentUntappd?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentUntappd"
                        ),
                "vkontakte" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentVkontakte?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentVkontakte"
                        ),
                "waad" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentAzureAd?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentAzureAd"
                        ),
                "weibo" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentWeibo?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentWeibo"
                        ),
                "windowslive" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive"
                        ),
                "wordpress" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentWordpress?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentWordpress"
                        ),
                "yahoo" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentYahoo?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentYahoo"
                        ),
                "yandex" =>
                    jsonWithoutDiscriminator.Deserialize<global::Auth0.ManagementApi.ConnectionResponseContentYandex?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::Auth0.ManagementApi.ConnectionResponseContentYandex"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            var baseProperties =
                json.Deserialize<ConnectionResponseContent.BaseProperties>(options)
                ?? throw new JsonException(
                    "Failed to deserialize ConnectionResponseContent.BaseProperties"
                );
            return new ConnectionResponseContent(discriminator, value)
            {
                Authentication = baseProperties.Authentication,
                Id = baseProperties.Id,
                Realms = baseProperties.Realms,
                DisplayName = baseProperties.DisplayName,
                EnabledClients = baseProperties.EnabledClients,
                IsDomainConnection = baseProperties.IsDomainConnection,
                Metadata = baseProperties.Metadata,
                Name = baseProperties.Name,
            };
        }

        public override void Write(
            Utf8JsonWriter writer,
            ConnectionResponseContent value,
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
                    "dropbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "bitbucket" => JsonSerializer.SerializeToNode(value.Value, options),
                    "auth0-oidc" => JsonSerializer.SerializeToNode(value.Value, options),
                    "auth0" => JsonSerializer.SerializeToNode(value.Value, options),
                    "baidu" => JsonSerializer.SerializeToNode(value.Value, options),
                    "bitly" => JsonSerializer.SerializeToNode(value.Value, options),
                    "box" => JsonSerializer.SerializeToNode(value.Value, options),
                    "custom" => JsonSerializer.SerializeToNode(value.Value, options),
                    "daccount" => JsonSerializer.SerializeToNode(value.Value, options),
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
                    "paypal" => JsonSerializer.SerializeToNode(value.Value, options),
                    "paypal-sandbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "pingfederate" => JsonSerializer.SerializeToNode(value.Value, options),
                    "planningcenter" => JsonSerializer.SerializeToNode(value.Value, options),
                    "salesforce-community" => JsonSerializer.SerializeToNode(value.Value, options),
                    "salesforce-sandbox" => JsonSerializer.SerializeToNode(value.Value, options),
                    "salesforce" => JsonSerializer.SerializeToNode(value.Value, options),
                    "samlp" => JsonSerializer.SerializeToNode(value.Value, options),
                    "sharepoint" => JsonSerializer.SerializeToNode(value.Value, options),
                    "shopify" => JsonSerializer.SerializeToNode(value.Value, options),
                    "shop" => JsonSerializer.SerializeToNode(value.Value, options),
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
                    new ConnectionResponseContent.BaseProperties
                    {
                        Authentication = value.Authentication,
                        Id = value.Id,
                        Realms = value.Realms,
                        DisplayName = value.DisplayName,
                        EnabledClients = value.EnabledClients,
                        IsDomainConnection = value.IsDomainConnection,
                        Metadata = value.Metadata,
                        Name = value.Name,
                    },
                    options
                )
                ?? throw new JsonException(
                    "Failed to serialize ConnectionResponseContent.BaseProperties"
                );
            foreach (var property in basePropertiesJson.AsObject())
            {
                json[property.Key] = property.Value;
            }
            json.WriteTo(writer, options);
        }

        public override ConnectionResponseContent ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new ConnectionResponseContent(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ConnectionResponseContent value,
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
        public Ad(global::Auth0.ManagementApi.ConnectionResponseContentAd value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentAd Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Ad(
            global::Auth0.ManagementApi.ConnectionResponseContentAd value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for adfs
    /// </summary>
    [Serializable]
    public struct Adfs
    {
        public Adfs(global::Auth0.ManagementApi.ConnectionResponseContentAdfs value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentAdfs Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Adfs(
            global::Auth0.ManagementApi.ConnectionResponseContentAdfs value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for amazon
    /// </summary>
    [Serializable]
    public struct Amazon
    {
        public Amazon(global::Auth0.ManagementApi.ConnectionResponseContentAmazon value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentAmazon Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Amazon(
            global::Auth0.ManagementApi.ConnectionResponseContentAmazon value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for apple
    /// </summary>
    [Serializable]
    public struct Apple
    {
        public Apple(global::Auth0.ManagementApi.ConnectionResponseContentApple value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentApple Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Apple(
            global::Auth0.ManagementApi.ConnectionResponseContentApple value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for dropbox
    /// </summary>
    [Serializable]
    public struct Dropbox
    {
        public Dropbox(global::Auth0.ManagementApi.ConnectionResponseContentDropbox value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentDropbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Dropbox(
            global::Auth0.ManagementApi.ConnectionResponseContentDropbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for bitbucket
    /// </summary>
    [Serializable]
    public struct Bitbucket
    {
        public Bitbucket(global::Auth0.ManagementApi.ConnectionResponseContentBitbucket value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentBitbucket Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Bitbucket(
            global::Auth0.ManagementApi.ConnectionResponseContentBitbucket value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for auth0-oidc
    /// </summary>
    [Serializable]
    public struct Auth0Oidc
    {
        public Auth0Oidc(global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Auth0Oidc(
            global::Auth0.ManagementApi.ConnectionResponseContentAuth0Oidc value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for auth0
    /// </summary>
    [Serializable]
    public struct Auth0
    {
        public Auth0(global::Auth0.ManagementApi.ConnectionResponseContentAuth0 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentAuth0 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Auth0(
            global::Auth0.ManagementApi.ConnectionResponseContentAuth0 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for baidu
    /// </summary>
    [Serializable]
    public struct Baidu
    {
        public Baidu(global::Auth0.ManagementApi.ConnectionResponseContentBaidu value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentBaidu Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Baidu(
            global::Auth0.ManagementApi.ConnectionResponseContentBaidu value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for bitly
    /// </summary>
    [Serializable]
    public struct Bitly
    {
        public Bitly(global::Auth0.ManagementApi.ConnectionResponseContentBitly value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentBitly Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Bitly(
            global::Auth0.ManagementApi.ConnectionResponseContentBitly value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for box
    /// </summary>
    [Serializable]
    public struct Box
    {
        public Box(global::Auth0.ManagementApi.ConnectionResponseContentBox value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentBox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Box(
            global::Auth0.ManagementApi.ConnectionResponseContentBox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for custom
    /// </summary>
    [Serializable]
    public struct Custom
    {
        public Custom(global::Auth0.ManagementApi.ConnectionResponseContentCustom value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentCustom Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Custom(
            global::Auth0.ManagementApi.ConnectionResponseContentCustom value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for daccount
    /// </summary>
    [Serializable]
    public struct Daccount
    {
        public Daccount(global::Auth0.ManagementApi.ConnectionResponseContentDaccount value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentDaccount Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Daccount(
            global::Auth0.ManagementApi.ConnectionResponseContentDaccount value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for dwolla
    /// </summary>
    [Serializable]
    public struct Dwolla
    {
        public Dwolla(global::Auth0.ManagementApi.ConnectionResponseContentDwolla value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentDwolla Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Dwolla(
            global::Auth0.ManagementApi.ConnectionResponseContentDwolla value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for email
    /// </summary>
    [Serializable]
    public struct Email
    {
        public Email(global::Auth0.ManagementApi.ConnectionResponseContentEmail value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentEmail Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Email(
            global::Auth0.ManagementApi.ConnectionResponseContentEmail value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for evernote-sandbox
    /// </summary>
    [Serializable]
    public struct EvernoteSandbox
    {
        public EvernoteSandbox(
            global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.EvernoteSandbox(
            global::Auth0.ManagementApi.ConnectionResponseContentEvernoteSandbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for evernote
    /// </summary>
    [Serializable]
    public struct Evernote
    {
        public Evernote(global::Auth0.ManagementApi.ConnectionResponseContentEvernote value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentEvernote Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Evernote(
            global::Auth0.ManagementApi.ConnectionResponseContentEvernote value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for exact
    /// </summary>
    [Serializable]
    public struct Exact
    {
        public Exact(global::Auth0.ManagementApi.ConnectionResponseContentExact value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentExact Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Exact(
            global::Auth0.ManagementApi.ConnectionResponseContentExact value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for facebook
    /// </summary>
    [Serializable]
    public struct Facebook
    {
        public Facebook(global::Auth0.ManagementApi.ConnectionResponseContentFacebook value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentFacebook Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Facebook(
            global::Auth0.ManagementApi.ConnectionResponseContentFacebook value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for fitbit
    /// </summary>
    [Serializable]
    public struct Fitbit
    {
        public Fitbit(global::Auth0.ManagementApi.ConnectionResponseContentFitbit value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentFitbit Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Fitbit(
            global::Auth0.ManagementApi.ConnectionResponseContentFitbit value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for github
    /// </summary>
    [Serializable]
    public struct Github
    {
        public Github(global::Auth0.ManagementApi.ConnectionResponseContentGitHub value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentGitHub Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Github(
            global::Auth0.ManagementApi.ConnectionResponseContentGitHub value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for google-apps
    /// </summary>
    [Serializable]
    public struct GoogleApps
    {
        public GoogleApps(global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.GoogleApps(
            global::Auth0.ManagementApi.ConnectionResponseContentGoogleApps value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for google-oauth2
    /// </summary>
    [Serializable]
    public struct GoogleOauth2
    {
        public GoogleOauth2(global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.GoogleOauth2(
            global::Auth0.ManagementApi.ConnectionResponseContentGoogleOAuth2 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for instagram
    /// </summary>
    [Serializable]
    public struct Instagram
    {
        public Instagram(global::Auth0.ManagementApi.ConnectionResponseContentInstagram value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentInstagram Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Instagram(
            global::Auth0.ManagementApi.ConnectionResponseContentInstagram value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for ip
    /// </summary>
    [Serializable]
    public struct Ip
    {
        public Ip(global::Auth0.ManagementApi.ConnectionResponseContentIp value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentIp Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Ip(
            global::Auth0.ManagementApi.ConnectionResponseContentIp value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for line
    /// </summary>
    [Serializable]
    public struct Line
    {
        public Line(global::Auth0.ManagementApi.ConnectionResponseContentLine value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentLine Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Line(
            global::Auth0.ManagementApi.ConnectionResponseContentLine value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for linkedin
    /// </summary>
    [Serializable]
    public struct Linkedin
    {
        public Linkedin(global::Auth0.ManagementApi.ConnectionResponseContentLinkedin value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentLinkedin Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Linkedin(
            global::Auth0.ManagementApi.ConnectionResponseContentLinkedin value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for oauth1
    /// </summary>
    [Serializable]
    public struct Oauth1
    {
        public Oauth1(global::Auth0.ManagementApi.ConnectionResponseContentOAuth1 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentOAuth1 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Oauth1(
            global::Auth0.ManagementApi.ConnectionResponseContentOAuth1 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for oauth2
    /// </summary>
    [Serializable]
    public struct Oauth2
    {
        public Oauth2(global::Auth0.ManagementApi.ConnectionResponseContentOAuth2 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentOAuth2 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Oauth2(
            global::Auth0.ManagementApi.ConnectionResponseContentOAuth2 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for office365
    /// </summary>
    [Serializable]
    public struct Office365
    {
        public Office365(global::Auth0.ManagementApi.ConnectionResponseContentOffice365 value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentOffice365 Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Office365(
            global::Auth0.ManagementApi.ConnectionResponseContentOffice365 value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for oidc
    /// </summary>
    [Serializable]
    public struct Oidc
    {
        public Oidc(global::Auth0.ManagementApi.ConnectionResponseContentOidc value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentOidc Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Oidc(
            global::Auth0.ManagementApi.ConnectionResponseContentOidc value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for okta
    /// </summary>
    [Serializable]
    public struct Okta
    {
        public Okta(global::Auth0.ManagementApi.ConnectionResponseContentOkta value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentOkta Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Okta(
            global::Auth0.ManagementApi.ConnectionResponseContentOkta value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for paypal
    /// </summary>
    [Serializable]
    public struct Paypal
    {
        public Paypal(global::Auth0.ManagementApi.ConnectionResponseContentPaypal value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentPaypal Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Paypal(
            global::Auth0.ManagementApi.ConnectionResponseContentPaypal value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for paypal-sandbox
    /// </summary>
    [Serializable]
    public struct PaypalSandbox
    {
        public PaypalSandbox(
            global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.PaypalSandbox(
            global::Auth0.ManagementApi.ConnectionResponseContentPaypalSandbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for pingfederate
    /// </summary>
    [Serializable]
    public struct Pingfederate
    {
        public Pingfederate(global::Auth0.ManagementApi.ConnectionResponseContentPingFederate value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentPingFederate Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Pingfederate(
            global::Auth0.ManagementApi.ConnectionResponseContentPingFederate value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for planningcenter
    /// </summary>
    [Serializable]
    public struct Planningcenter
    {
        public Planningcenter(
            global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Planningcenter(
            global::Auth0.ManagementApi.ConnectionResponseContentPlanningCenter value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for salesforce-community
    /// </summary>
    [Serializable]
    public struct SalesforceCommunity
    {
        public SalesforceCommunity(
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.SalesforceCommunity(
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforceCommunity value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for salesforce-sandbox
    /// </summary>
    [Serializable]
    public struct SalesforceSandbox
    {
        public SalesforceSandbox(
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.SalesforceSandbox(
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforceSandbox value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for salesforce
    /// </summary>
    [Serializable]
    public struct Salesforce
    {
        public Salesforce(global::Auth0.ManagementApi.ConnectionResponseContentSalesforce value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSalesforce Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Salesforce(
            global::Auth0.ManagementApi.ConnectionResponseContentSalesforce value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for samlp
    /// </summary>
    [Serializable]
    public struct Samlp
    {
        public Samlp(global::Auth0.ManagementApi.ConnectionResponseContentSaml value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSaml Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Samlp(
            global::Auth0.ManagementApi.ConnectionResponseContentSaml value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for sharepoint
    /// </summary>
    [Serializable]
    public struct Sharepoint
    {
        public Sharepoint(global::Auth0.ManagementApi.ConnectionResponseContentSharepoint value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSharepoint Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Sharepoint(
            global::Auth0.ManagementApi.ConnectionResponseContentSharepoint value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for shopify
    /// </summary>
    [Serializable]
    public struct Shopify
    {
        public Shopify(global::Auth0.ManagementApi.ConnectionResponseContentShopify value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentShopify Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Shopify(
            global::Auth0.ManagementApi.ConnectionResponseContentShopify value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for shop
    /// </summary>
    [Serializable]
    public struct Shop
    {
        public Shop(global::Auth0.ManagementApi.ConnectionResponseContentShop value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentShop Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Shop(
            global::Auth0.ManagementApi.ConnectionResponseContentShop value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for sms
    /// </summary>
    [Serializable]
    public struct Sms
    {
        public Sms(global::Auth0.ManagementApi.ConnectionResponseContentSms value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSms Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Sms(
            global::Auth0.ManagementApi.ConnectionResponseContentSms value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for soundcloud
    /// </summary>
    [Serializable]
    public struct Soundcloud
    {
        public Soundcloud(global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Soundcloud(
            global::Auth0.ManagementApi.ConnectionResponseContentSoundcloud value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for thirtysevensignals
    /// </summary>
    [Serializable]
    public struct Thirtysevensignals
    {
        public Thirtysevensignals(
            global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals value
        )
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Thirtysevensignals(
            global::Auth0.ManagementApi.ConnectionResponseContentThirtySevenSignals value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for twitter
    /// </summary>
    [Serializable]
    public struct Twitter
    {
        public Twitter(global::Auth0.ManagementApi.ConnectionResponseContentTwitter value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentTwitter Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Twitter(
            global::Auth0.ManagementApi.ConnectionResponseContentTwitter value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for untappd
    /// </summary>
    [Serializable]
    public struct Untappd
    {
        public Untappd(global::Auth0.ManagementApi.ConnectionResponseContentUntappd value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentUntappd Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Untappd(
            global::Auth0.ManagementApi.ConnectionResponseContentUntappd value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for vkontakte
    /// </summary>
    [Serializable]
    public struct Vkontakte
    {
        public Vkontakte(global::Auth0.ManagementApi.ConnectionResponseContentVkontakte value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentVkontakte Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Vkontakte(
            global::Auth0.ManagementApi.ConnectionResponseContentVkontakte value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for waad
    /// </summary>
    [Serializable]
    public struct Waad
    {
        public Waad(global::Auth0.ManagementApi.ConnectionResponseContentAzureAd value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentAzureAd Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Waad(
            global::Auth0.ManagementApi.ConnectionResponseContentAzureAd value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for weibo
    /// </summary>
    [Serializable]
    public struct Weibo
    {
        public Weibo(global::Auth0.ManagementApi.ConnectionResponseContentWeibo value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentWeibo Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Weibo(
            global::Auth0.ManagementApi.ConnectionResponseContentWeibo value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for windowslive
    /// </summary>
    [Serializable]
    public struct Windowslive
    {
        public Windowslive(global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Windowslive(
            global::Auth0.ManagementApi.ConnectionResponseContentWindowsLive value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for wordpress
    /// </summary>
    [Serializable]
    public struct Wordpress
    {
        public Wordpress(global::Auth0.ManagementApi.ConnectionResponseContentWordpress value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentWordpress Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Wordpress(
            global::Auth0.ManagementApi.ConnectionResponseContentWordpress value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for yahoo
    /// </summary>
    [Serializable]
    public struct Yahoo
    {
        public Yahoo(global::Auth0.ManagementApi.ConnectionResponseContentYahoo value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentYahoo Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Yahoo(
            global::Auth0.ManagementApi.ConnectionResponseContentYahoo value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for yandex
    /// </summary>
    [Serializable]
    public struct Yandex
    {
        public Yandex(global::Auth0.ManagementApi.ConnectionResponseContentYandex value)
        {
            Value = value;
        }

        internal global::Auth0.ManagementApi.ConnectionResponseContentYandex Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ConnectionResponseContent.Yandex(
            global::Auth0.ManagementApi.ConnectionResponseContentYandex value
        ) => new(value);
    }
}
