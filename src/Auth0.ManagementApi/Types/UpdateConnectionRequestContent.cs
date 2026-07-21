// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(UpdateConnectionRequestContent.JsonConverter))]
[Serializable]
public class UpdateConnectionRequestContent
{
    private UpdateConnectionRequestContent(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Type discriminator
    /// </summary>
    [JsonIgnore]
    public string Type { get; internal set; }

    /// <summary>
    /// Union value
    /// </summary>
    [JsonIgnore]
    public object? Value { get; internal set; }

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentAd value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentAd(
        Auth0.ManagementApi.UpdateConnectionRequestContentAd value
    ) => new("updateConnectionRequestContentAd", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentAdfs value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentAdfs(
        Auth0.ManagementApi.UpdateConnectionRequestContentAdfs value
    ) => new("updateConnectionRequestContentAdfs", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentAmazon value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentAmazon(
        Auth0.ManagementApi.UpdateConnectionRequestContentAmazon value
    ) => new("updateConnectionRequestContentAmazon", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentApple value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentApple(
        Auth0.ManagementApi.UpdateConnectionRequestContentApple value
    ) => new("updateConnectionRequestContentApple", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentAuth0Oidc(
        Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc value
    ) => new("updateConnectionRequestContentAuth0Oidc", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentAuth0 value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentAuth0(
        Auth0.ManagementApi.UpdateConnectionRequestContentAuth0 value
    ) => new("updateConnectionRequestContentAuth0", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentBaidu value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentBaidu(
        Auth0.ManagementApi.UpdateConnectionRequestContentBaidu value
    ) => new("updateConnectionRequestContentBaidu", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentBitbucket(
        Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket value
    ) => new("updateConnectionRequestContentBitbucket", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentBitly value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentBitly(
        Auth0.ManagementApi.UpdateConnectionRequestContentBitly value
    ) => new("updateConnectionRequestContentBitly", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentBox value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentBox(
        Auth0.ManagementApi.UpdateConnectionRequestContentBox value
    ) => new("updateConnectionRequestContentBox", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentCustom value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentCustom(
        Auth0.ManagementApi.UpdateConnectionRequestContentCustom value
    ) => new("updateConnectionRequestContentCustom", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentDaccount value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentDaccount(
        Auth0.ManagementApi.UpdateConnectionRequestContentDaccount value
    ) => new("updateConnectionRequestContentDaccount", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentDropbox value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentDropbox(
        Auth0.ManagementApi.UpdateConnectionRequestContentDropbox value
    ) => new("updateConnectionRequestContentDropbox", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentDwolla value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentDwolla(
        Auth0.ManagementApi.UpdateConnectionRequestContentDwolla value
    ) => new("updateConnectionRequestContentDwolla", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentEmail value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentEmail(
        Auth0.ManagementApi.UpdateConnectionRequestContentEmail value
    ) => new("updateConnectionRequestContentEmail", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentEvernoteSandbox(
        Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox value
    ) => new("updateConnectionRequestContentEvernoteSandbox", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentEvernote value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentEvernote(
        Auth0.ManagementApi.UpdateConnectionRequestContentEvernote value
    ) => new("updateConnectionRequestContentEvernote", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentExact value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentExact(
        Auth0.ManagementApi.UpdateConnectionRequestContentExact value
    ) => new("updateConnectionRequestContentExact", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentFacebook value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentFacebook(
        Auth0.ManagementApi.UpdateConnectionRequestContentFacebook value
    ) => new("updateConnectionRequestContentFacebook", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentFitbit value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentFitbit(
        Auth0.ManagementApi.UpdateConnectionRequestContentFitbit value
    ) => new("updateConnectionRequestContentFitbit", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentGitHub value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentGitHub(
        Auth0.ManagementApi.UpdateConnectionRequestContentGitHub value
    ) => new("updateConnectionRequestContentGitHub", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentGoogleApps(
        Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps value
    ) => new("updateConnectionRequestContentGoogleApps", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2 value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentGoogleOAuth2(
        Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2 value
    ) => new("updateConnectionRequestContentGoogleOAuth2", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentInstagram value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentInstagram(
        Auth0.ManagementApi.UpdateConnectionRequestContentInstagram value
    ) => new("updateConnectionRequestContentInstagram", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentIp value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentIp(
        Auth0.ManagementApi.UpdateConnectionRequestContentIp value
    ) => new("updateConnectionRequestContentIp", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentLine value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentLine(
        Auth0.ManagementApi.UpdateConnectionRequestContentLine value
    ) => new("updateConnectionRequestContentLine", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentLinkedin(
        Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin value
    ) => new("updateConnectionRequestContentLinkedin", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1 value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentOAuth1(
        Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1 value
    ) => new("updateConnectionRequestContentOAuth1", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2 value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentOAuth2(
        Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2 value
    ) => new("updateConnectionRequestContentOAuth2", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentOffice365 value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentOffice365(
        Auth0.ManagementApi.UpdateConnectionRequestContentOffice365 value
    ) => new("updateConnectionRequestContentOffice365", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentOidc value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentOidc(
        Auth0.ManagementApi.UpdateConnectionRequestContentOidc value
    ) => new("updateConnectionRequestContentOidc", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentOkta value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentOkta(
        Auth0.ManagementApi.UpdateConnectionRequestContentOkta value
    ) => new("updateConnectionRequestContentOkta", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentPaypal value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentPaypal(
        Auth0.ManagementApi.UpdateConnectionRequestContentPaypal value
    ) => new("updateConnectionRequestContentPaypal", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentPaypalSandbox(
        Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox value
    ) => new("updateConnectionRequestContentPaypalSandbox", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentPingFederate(
        Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate value
    ) => new("updateConnectionRequestContentPingFederate", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentPlanningCenter(
        Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter value
    ) => new("updateConnectionRequestContentPlanningCenter", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSalesforceCommunity(
        Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity value
    ) => new("updateConnectionRequestContentSalesforceCommunity", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSalesforceSandbox(
        Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox value
    ) => new("updateConnectionRequestContentSalesforceSandbox", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSalesforce(
        Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce value
    ) => new("updateConnectionRequestContentSalesforce", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSaml value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSaml(
        Auth0.ManagementApi.UpdateConnectionRequestContentSaml value
    ) => new("updateConnectionRequestContentSaml", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSharepoint(
        Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint value
    ) => new("updateConnectionRequestContentSharepoint", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentShopify value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentShopify(
        Auth0.ManagementApi.UpdateConnectionRequestContentShopify value
    ) => new("updateConnectionRequestContentShopify", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentShop value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentShop(
        Auth0.ManagementApi.UpdateConnectionRequestContentShop value
    ) => new("updateConnectionRequestContentShop", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSms value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSms(
        Auth0.ManagementApi.UpdateConnectionRequestContentSms value
    ) => new("updateConnectionRequestContentSms", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentSoundcloud(
        Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud value
    ) => new("updateConnectionRequestContentSoundcloud", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentThirtySevenSignals(
        Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals value
    ) => new("updateConnectionRequestContentThirtySevenSignals", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentTwitter value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentTwitter(
        Auth0.ManagementApi.UpdateConnectionRequestContentTwitter value
    ) => new("updateConnectionRequestContentTwitter", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentUntappd value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentUntappd(
        Auth0.ManagementApi.UpdateConnectionRequestContentUntappd value
    ) => new("updateConnectionRequestContentUntappd", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentVkontakte(
        Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte value
    ) => new("updateConnectionRequestContentVkontakte", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentAzureAd(
        Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd value
    ) => new("updateConnectionRequestContentAzureAd", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentWeibo value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentWeibo(
        Auth0.ManagementApi.UpdateConnectionRequestContentWeibo value
    ) => new("updateConnectionRequestContentWeibo", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentWindowsLive(
        Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive value
    ) => new("updateConnectionRequestContentWindowsLive", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentWordpress value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentWordpress(
        Auth0.ManagementApi.UpdateConnectionRequestContentWordpress value
    ) => new("updateConnectionRequestContentWordpress", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentYahoo value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentYahoo(
        Auth0.ManagementApi.UpdateConnectionRequestContentYahoo value
    ) => new("updateConnectionRequestContentYahoo", value);

    /// <summary>
    /// Factory method to create a union from a Auth0.ManagementApi.UpdateConnectionRequestContentYandex value.
    /// </summary>
    public static UpdateConnectionRequestContent FromUpdateConnectionRequestContentYandex(
        Auth0.ManagementApi.UpdateConnectionRequestContentYandex value
    ) => new("updateConnectionRequestContentYandex", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentAd"
    /// </summary>
    public bool IsUpdateConnectionRequestContentAd() => Type == "updateConnectionRequestContentAd";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentAdfs"
    /// </summary>
    public bool IsUpdateConnectionRequestContentAdfs() =>
        Type == "updateConnectionRequestContentAdfs";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentAmazon"
    /// </summary>
    public bool IsUpdateConnectionRequestContentAmazon() =>
        Type == "updateConnectionRequestContentAmazon";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentApple"
    /// </summary>
    public bool IsUpdateConnectionRequestContentApple() =>
        Type == "updateConnectionRequestContentApple";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentAuth0Oidc"
    /// </summary>
    public bool IsUpdateConnectionRequestContentAuth0Oidc() =>
        Type == "updateConnectionRequestContentAuth0Oidc";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentAuth0"
    /// </summary>
    public bool IsUpdateConnectionRequestContentAuth0() =>
        Type == "updateConnectionRequestContentAuth0";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentBaidu"
    /// </summary>
    public bool IsUpdateConnectionRequestContentBaidu() =>
        Type == "updateConnectionRequestContentBaidu";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentBitbucket"
    /// </summary>
    public bool IsUpdateConnectionRequestContentBitbucket() =>
        Type == "updateConnectionRequestContentBitbucket";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentBitly"
    /// </summary>
    public bool IsUpdateConnectionRequestContentBitly() =>
        Type == "updateConnectionRequestContentBitly";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentBox"
    /// </summary>
    public bool IsUpdateConnectionRequestContentBox() =>
        Type == "updateConnectionRequestContentBox";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentCustom"
    /// </summary>
    public bool IsUpdateConnectionRequestContentCustom() =>
        Type == "updateConnectionRequestContentCustom";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentDaccount"
    /// </summary>
    public bool IsUpdateConnectionRequestContentDaccount() =>
        Type == "updateConnectionRequestContentDaccount";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentDropbox"
    /// </summary>
    public bool IsUpdateConnectionRequestContentDropbox() =>
        Type == "updateConnectionRequestContentDropbox";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentDwolla"
    /// </summary>
    public bool IsUpdateConnectionRequestContentDwolla() =>
        Type == "updateConnectionRequestContentDwolla";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentEmail"
    /// </summary>
    public bool IsUpdateConnectionRequestContentEmail() =>
        Type == "updateConnectionRequestContentEmail";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentEvernoteSandbox"
    /// </summary>
    public bool IsUpdateConnectionRequestContentEvernoteSandbox() =>
        Type == "updateConnectionRequestContentEvernoteSandbox";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentEvernote"
    /// </summary>
    public bool IsUpdateConnectionRequestContentEvernote() =>
        Type == "updateConnectionRequestContentEvernote";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentExact"
    /// </summary>
    public bool IsUpdateConnectionRequestContentExact() =>
        Type == "updateConnectionRequestContentExact";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentFacebook"
    /// </summary>
    public bool IsUpdateConnectionRequestContentFacebook() =>
        Type == "updateConnectionRequestContentFacebook";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentFitbit"
    /// </summary>
    public bool IsUpdateConnectionRequestContentFitbit() =>
        Type == "updateConnectionRequestContentFitbit";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentGitHub"
    /// </summary>
    public bool IsUpdateConnectionRequestContentGitHub() =>
        Type == "updateConnectionRequestContentGitHub";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentGoogleApps"
    /// </summary>
    public bool IsUpdateConnectionRequestContentGoogleApps() =>
        Type == "updateConnectionRequestContentGoogleApps";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentGoogleOAuth2"
    /// </summary>
    public bool IsUpdateConnectionRequestContentGoogleOAuth2() =>
        Type == "updateConnectionRequestContentGoogleOAuth2";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentInstagram"
    /// </summary>
    public bool IsUpdateConnectionRequestContentInstagram() =>
        Type == "updateConnectionRequestContentInstagram";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentIp"
    /// </summary>
    public bool IsUpdateConnectionRequestContentIp() => Type == "updateConnectionRequestContentIp";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentLine"
    /// </summary>
    public bool IsUpdateConnectionRequestContentLine() =>
        Type == "updateConnectionRequestContentLine";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentLinkedin"
    /// </summary>
    public bool IsUpdateConnectionRequestContentLinkedin() =>
        Type == "updateConnectionRequestContentLinkedin";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentOAuth1"
    /// </summary>
    public bool IsUpdateConnectionRequestContentOAuth1() =>
        Type == "updateConnectionRequestContentOAuth1";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentOAuth2"
    /// </summary>
    public bool IsUpdateConnectionRequestContentOAuth2() =>
        Type == "updateConnectionRequestContentOAuth2";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentOffice365"
    /// </summary>
    public bool IsUpdateConnectionRequestContentOffice365() =>
        Type == "updateConnectionRequestContentOffice365";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentOidc"
    /// </summary>
    public bool IsUpdateConnectionRequestContentOidc() =>
        Type == "updateConnectionRequestContentOidc";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentOkta"
    /// </summary>
    public bool IsUpdateConnectionRequestContentOkta() =>
        Type == "updateConnectionRequestContentOkta";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentPaypal"
    /// </summary>
    public bool IsUpdateConnectionRequestContentPaypal() =>
        Type == "updateConnectionRequestContentPaypal";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentPaypalSandbox"
    /// </summary>
    public bool IsUpdateConnectionRequestContentPaypalSandbox() =>
        Type == "updateConnectionRequestContentPaypalSandbox";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentPingFederate"
    /// </summary>
    public bool IsUpdateConnectionRequestContentPingFederate() =>
        Type == "updateConnectionRequestContentPingFederate";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentPlanningCenter"
    /// </summary>
    public bool IsUpdateConnectionRequestContentPlanningCenter() =>
        Type == "updateConnectionRequestContentPlanningCenter";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSalesforceCommunity"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSalesforceCommunity() =>
        Type == "updateConnectionRequestContentSalesforceCommunity";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSalesforceSandbox"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSalesforceSandbox() =>
        Type == "updateConnectionRequestContentSalesforceSandbox";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSalesforce"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSalesforce() =>
        Type == "updateConnectionRequestContentSalesforce";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSaml"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSaml() =>
        Type == "updateConnectionRequestContentSaml";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSharepoint"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSharepoint() =>
        Type == "updateConnectionRequestContentSharepoint";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentShopify"
    /// </summary>
    public bool IsUpdateConnectionRequestContentShopify() =>
        Type == "updateConnectionRequestContentShopify";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentShop"
    /// </summary>
    public bool IsUpdateConnectionRequestContentShop() =>
        Type == "updateConnectionRequestContentShop";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSms"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSms() =>
        Type == "updateConnectionRequestContentSms";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentSoundcloud"
    /// </summary>
    public bool IsUpdateConnectionRequestContentSoundcloud() =>
        Type == "updateConnectionRequestContentSoundcloud";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentThirtySevenSignals"
    /// </summary>
    public bool IsUpdateConnectionRequestContentThirtySevenSignals() =>
        Type == "updateConnectionRequestContentThirtySevenSignals";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentTwitter"
    /// </summary>
    public bool IsUpdateConnectionRequestContentTwitter() =>
        Type == "updateConnectionRequestContentTwitter";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentUntappd"
    /// </summary>
    public bool IsUpdateConnectionRequestContentUntappd() =>
        Type == "updateConnectionRequestContentUntappd";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentVkontakte"
    /// </summary>
    public bool IsUpdateConnectionRequestContentVkontakte() =>
        Type == "updateConnectionRequestContentVkontakte";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentAzureAd"
    /// </summary>
    public bool IsUpdateConnectionRequestContentAzureAd() =>
        Type == "updateConnectionRequestContentAzureAd";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentWeibo"
    /// </summary>
    public bool IsUpdateConnectionRequestContentWeibo() =>
        Type == "updateConnectionRequestContentWeibo";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentWindowsLive"
    /// </summary>
    public bool IsUpdateConnectionRequestContentWindowsLive() =>
        Type == "updateConnectionRequestContentWindowsLive";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentWordpress"
    /// </summary>
    public bool IsUpdateConnectionRequestContentWordpress() =>
        Type == "updateConnectionRequestContentWordpress";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentYahoo"
    /// </summary>
    public bool IsUpdateConnectionRequestContentYahoo() =>
        Type == "updateConnectionRequestContentYahoo";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateConnectionRequestContentYandex"
    /// </summary>
    public bool IsUpdateConnectionRequestContentYandex() =>
        Type == "updateConnectionRequestContentYandex";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAd"/> if <see cref="Type"/> is 'updateConnectionRequestContentAd', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentAd'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentAd AsUpdateConnectionRequestContentAd() =>
        IsUpdateConnectionRequestContentAd()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentAd)Value!
            : throw new ManagementException("Union type is not 'updateConnectionRequestContentAd'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAdfs"/> if <see cref="Type"/> is 'updateConnectionRequestContentAdfs', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentAdfs'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentAdfs AsUpdateConnectionRequestContentAdfs() =>
        IsUpdateConnectionRequestContentAdfs()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentAdfs)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentAdfs'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAmazon"/> if <see cref="Type"/> is 'updateConnectionRequestContentAmazon', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentAmazon'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentAmazon AsUpdateConnectionRequestContentAmazon() =>
        IsUpdateConnectionRequestContentAmazon()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentAmazon)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentAmazon'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentApple"/> if <see cref="Type"/> is 'updateConnectionRequestContentApple', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentApple'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentApple AsUpdateConnectionRequestContentApple() =>
        IsUpdateConnectionRequestContentApple()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentApple)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentApple'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc"/> if <see cref="Type"/> is 'updateConnectionRequestContentAuth0Oidc', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentAuth0Oidc'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc AsUpdateConnectionRequestContentAuth0Oidc() =>
        IsUpdateConnectionRequestContentAuth0Oidc()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentAuth0Oidc'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAuth0"/> if <see cref="Type"/> is 'updateConnectionRequestContentAuth0', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentAuth0'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentAuth0 AsUpdateConnectionRequestContentAuth0() =>
        IsUpdateConnectionRequestContentAuth0()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentAuth0)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentAuth0'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBaidu"/> if <see cref="Type"/> is 'updateConnectionRequestContentBaidu', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentBaidu'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentBaidu AsUpdateConnectionRequestContentBaidu() =>
        IsUpdateConnectionRequestContentBaidu()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentBaidu)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentBaidu'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket"/> if <see cref="Type"/> is 'updateConnectionRequestContentBitbucket', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentBitbucket'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket AsUpdateConnectionRequestContentBitbucket() =>
        IsUpdateConnectionRequestContentBitbucket()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentBitbucket'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBitly"/> if <see cref="Type"/> is 'updateConnectionRequestContentBitly', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentBitly'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentBitly AsUpdateConnectionRequestContentBitly() =>
        IsUpdateConnectionRequestContentBitly()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentBitly)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentBitly'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBox"/> if <see cref="Type"/> is 'updateConnectionRequestContentBox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentBox'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentBox AsUpdateConnectionRequestContentBox() =>
        IsUpdateConnectionRequestContentBox()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentBox)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentBox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentCustom"/> if <see cref="Type"/> is 'updateConnectionRequestContentCustom', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentCustom'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentCustom AsUpdateConnectionRequestContentCustom() =>
        IsUpdateConnectionRequestContentCustom()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentCustom)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentCustom'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentDaccount"/> if <see cref="Type"/> is 'updateConnectionRequestContentDaccount', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentDaccount'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentDaccount AsUpdateConnectionRequestContentDaccount() =>
        IsUpdateConnectionRequestContentDaccount()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentDaccount)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentDaccount'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentDropbox"/> if <see cref="Type"/> is 'updateConnectionRequestContentDropbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentDropbox'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentDropbox AsUpdateConnectionRequestContentDropbox() =>
        IsUpdateConnectionRequestContentDropbox()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentDropbox)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentDropbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentDwolla"/> if <see cref="Type"/> is 'updateConnectionRequestContentDwolla', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentDwolla'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentDwolla AsUpdateConnectionRequestContentDwolla() =>
        IsUpdateConnectionRequestContentDwolla()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentDwolla)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentDwolla'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentEmail"/> if <see cref="Type"/> is 'updateConnectionRequestContentEmail', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentEmail'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentEmail AsUpdateConnectionRequestContentEmail() =>
        IsUpdateConnectionRequestContentEmail()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentEmail)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentEmail'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox"/> if <see cref="Type"/> is 'updateConnectionRequestContentEvernoteSandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentEvernoteSandbox'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox AsUpdateConnectionRequestContentEvernoteSandbox() =>
        IsUpdateConnectionRequestContentEvernoteSandbox()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentEvernoteSandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentEvernote"/> if <see cref="Type"/> is 'updateConnectionRequestContentEvernote', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentEvernote'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentEvernote AsUpdateConnectionRequestContentEvernote() =>
        IsUpdateConnectionRequestContentEvernote()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentEvernote)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentEvernote'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentExact"/> if <see cref="Type"/> is 'updateConnectionRequestContentExact', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentExact'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentExact AsUpdateConnectionRequestContentExact() =>
        IsUpdateConnectionRequestContentExact()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentExact)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentExact'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentFacebook"/> if <see cref="Type"/> is 'updateConnectionRequestContentFacebook', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentFacebook'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentFacebook AsUpdateConnectionRequestContentFacebook() =>
        IsUpdateConnectionRequestContentFacebook()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentFacebook)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentFacebook'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentFitbit"/> if <see cref="Type"/> is 'updateConnectionRequestContentFitbit', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentFitbit'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentFitbit AsUpdateConnectionRequestContentFitbit() =>
        IsUpdateConnectionRequestContentFitbit()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentFitbit)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentFitbit'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentGitHub"/> if <see cref="Type"/> is 'updateConnectionRequestContentGitHub', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentGitHub'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentGitHub AsUpdateConnectionRequestContentGitHub() =>
        IsUpdateConnectionRequestContentGitHub()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentGitHub)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentGitHub'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps"/> if <see cref="Type"/> is 'updateConnectionRequestContentGoogleApps', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentGoogleApps'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps AsUpdateConnectionRequestContentGoogleApps() =>
        IsUpdateConnectionRequestContentGoogleApps()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentGoogleApps'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2"/> if <see cref="Type"/> is 'updateConnectionRequestContentGoogleOAuth2', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentGoogleOAuth2'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2 AsUpdateConnectionRequestContentGoogleOAuth2() =>
        IsUpdateConnectionRequestContentGoogleOAuth2()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentGoogleOAuth2'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentInstagram"/> if <see cref="Type"/> is 'updateConnectionRequestContentInstagram', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentInstagram'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentInstagram AsUpdateConnectionRequestContentInstagram() =>
        IsUpdateConnectionRequestContentInstagram()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentInstagram)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentInstagram'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentIp"/> if <see cref="Type"/> is 'updateConnectionRequestContentIp', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentIp'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentIp AsUpdateConnectionRequestContentIp() =>
        IsUpdateConnectionRequestContentIp()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentIp)Value!
            : throw new ManagementException("Union type is not 'updateConnectionRequestContentIp'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentLine"/> if <see cref="Type"/> is 'updateConnectionRequestContentLine', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentLine'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentLine AsUpdateConnectionRequestContentLine() =>
        IsUpdateConnectionRequestContentLine()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentLine)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentLine'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin"/> if <see cref="Type"/> is 'updateConnectionRequestContentLinkedin', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentLinkedin'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin AsUpdateConnectionRequestContentLinkedin() =>
        IsUpdateConnectionRequestContentLinkedin()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentLinkedin'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1"/> if <see cref="Type"/> is 'updateConnectionRequestContentOAuth1', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentOAuth1'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1 AsUpdateConnectionRequestContentOAuth1() =>
        IsUpdateConnectionRequestContentOAuth1()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentOAuth1'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2"/> if <see cref="Type"/> is 'updateConnectionRequestContentOAuth2', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentOAuth2'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2 AsUpdateConnectionRequestContentOAuth2() =>
        IsUpdateConnectionRequestContentOAuth2()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentOAuth2'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOffice365"/> if <see cref="Type"/> is 'updateConnectionRequestContentOffice365', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentOffice365'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentOffice365 AsUpdateConnectionRequestContentOffice365() =>
        IsUpdateConnectionRequestContentOffice365()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentOffice365)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentOffice365'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOidc"/> if <see cref="Type"/> is 'updateConnectionRequestContentOidc', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentOidc'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentOidc AsUpdateConnectionRequestContentOidc() =>
        IsUpdateConnectionRequestContentOidc()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentOidc)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentOidc'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOkta"/> if <see cref="Type"/> is 'updateConnectionRequestContentOkta', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentOkta'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentOkta AsUpdateConnectionRequestContentOkta() =>
        IsUpdateConnectionRequestContentOkta()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentOkta)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentOkta'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPaypal"/> if <see cref="Type"/> is 'updateConnectionRequestContentPaypal', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentPaypal'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentPaypal AsUpdateConnectionRequestContentPaypal() =>
        IsUpdateConnectionRequestContentPaypal()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentPaypal)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentPaypal'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox"/> if <see cref="Type"/> is 'updateConnectionRequestContentPaypalSandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentPaypalSandbox'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox AsUpdateConnectionRequestContentPaypalSandbox() =>
        IsUpdateConnectionRequestContentPaypalSandbox()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentPaypalSandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate"/> if <see cref="Type"/> is 'updateConnectionRequestContentPingFederate', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentPingFederate'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate AsUpdateConnectionRequestContentPingFederate() =>
        IsUpdateConnectionRequestContentPingFederate()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentPingFederate'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter"/> if <see cref="Type"/> is 'updateConnectionRequestContentPlanningCenter', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentPlanningCenter'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter AsUpdateConnectionRequestContentPlanningCenter() =>
        IsUpdateConnectionRequestContentPlanningCenter()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentPlanningCenter'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity"/> if <see cref="Type"/> is 'updateConnectionRequestContentSalesforceCommunity', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSalesforceCommunity'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity AsUpdateConnectionRequestContentSalesforceCommunity() =>
        IsUpdateConnectionRequestContentSalesforceCommunity()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSalesforceCommunity'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox"/> if <see cref="Type"/> is 'updateConnectionRequestContentSalesforceSandbox', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSalesforceSandbox'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox AsUpdateConnectionRequestContentSalesforceSandbox() =>
        IsUpdateConnectionRequestContentSalesforceSandbox()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSalesforceSandbox'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce"/> if <see cref="Type"/> is 'updateConnectionRequestContentSalesforce', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSalesforce'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce AsUpdateConnectionRequestContentSalesforce() =>
        IsUpdateConnectionRequestContentSalesforce()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSalesforce'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSaml"/> if <see cref="Type"/> is 'updateConnectionRequestContentSaml', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSaml'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSaml AsUpdateConnectionRequestContentSaml() =>
        IsUpdateConnectionRequestContentSaml()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSaml)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSaml'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint"/> if <see cref="Type"/> is 'updateConnectionRequestContentSharepoint', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSharepoint'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint AsUpdateConnectionRequestContentSharepoint() =>
        IsUpdateConnectionRequestContentSharepoint()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSharepoint'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentShopify"/> if <see cref="Type"/> is 'updateConnectionRequestContentShopify', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentShopify'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentShopify AsUpdateConnectionRequestContentShopify() =>
        IsUpdateConnectionRequestContentShopify()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentShopify)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentShopify'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentShop"/> if <see cref="Type"/> is 'updateConnectionRequestContentShop', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentShop'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentShop AsUpdateConnectionRequestContentShop() =>
        IsUpdateConnectionRequestContentShop()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentShop)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentShop'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSms"/> if <see cref="Type"/> is 'updateConnectionRequestContentSms', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSms'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSms AsUpdateConnectionRequestContentSms() =>
        IsUpdateConnectionRequestContentSms()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSms)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSms'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud"/> if <see cref="Type"/> is 'updateConnectionRequestContentSoundcloud', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentSoundcloud'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud AsUpdateConnectionRequestContentSoundcloud() =>
        IsUpdateConnectionRequestContentSoundcloud()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentSoundcloud'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals"/> if <see cref="Type"/> is 'updateConnectionRequestContentThirtySevenSignals', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentThirtySevenSignals'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals AsUpdateConnectionRequestContentThirtySevenSignals() =>
        IsUpdateConnectionRequestContentThirtySevenSignals()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentThirtySevenSignals'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentTwitter"/> if <see cref="Type"/> is 'updateConnectionRequestContentTwitter', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentTwitter'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentTwitter AsUpdateConnectionRequestContentTwitter() =>
        IsUpdateConnectionRequestContentTwitter()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentTwitter)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentTwitter'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentUntappd"/> if <see cref="Type"/> is 'updateConnectionRequestContentUntappd', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentUntappd'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentUntappd AsUpdateConnectionRequestContentUntappd() =>
        IsUpdateConnectionRequestContentUntappd()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentUntappd)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentUntappd'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte"/> if <see cref="Type"/> is 'updateConnectionRequestContentVkontakte', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentVkontakte'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte AsUpdateConnectionRequestContentVkontakte() =>
        IsUpdateConnectionRequestContentVkontakte()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentVkontakte'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd"/> if <see cref="Type"/> is 'updateConnectionRequestContentAzureAd', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentAzureAd'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd AsUpdateConnectionRequestContentAzureAd() =>
        IsUpdateConnectionRequestContentAzureAd()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentAzureAd'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentWeibo"/> if <see cref="Type"/> is 'updateConnectionRequestContentWeibo', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentWeibo'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentWeibo AsUpdateConnectionRequestContentWeibo() =>
        IsUpdateConnectionRequestContentWeibo()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentWeibo)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentWeibo'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive"/> if <see cref="Type"/> is 'updateConnectionRequestContentWindowsLive', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentWindowsLive'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive AsUpdateConnectionRequestContentWindowsLive() =>
        IsUpdateConnectionRequestContentWindowsLive()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentWindowsLive'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentWordpress"/> if <see cref="Type"/> is 'updateConnectionRequestContentWordpress', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentWordpress'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentWordpress AsUpdateConnectionRequestContentWordpress() =>
        IsUpdateConnectionRequestContentWordpress()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentWordpress)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentWordpress'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentYahoo"/> if <see cref="Type"/> is 'updateConnectionRequestContentYahoo', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentYahoo'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentYahoo AsUpdateConnectionRequestContentYahoo() =>
        IsUpdateConnectionRequestContentYahoo()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentYahoo)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentYahoo'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentYandex"/> if <see cref="Type"/> is 'updateConnectionRequestContentYandex', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'updateConnectionRequestContentYandex'.</exception>
    public Auth0.ManagementApi.UpdateConnectionRequestContentYandex AsUpdateConnectionRequestContentYandex() =>
        IsUpdateConnectionRequestContentYandex()
            ? (Auth0.ManagementApi.UpdateConnectionRequestContentYandex)Value!
            : throw new ManagementException(
                "Union type is not 'updateConnectionRequestContentYandex'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAd"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentAd(
        out Auth0.ManagementApi.UpdateConnectionRequestContentAd? value
    )
    {
        if (Type == "updateConnectionRequestContentAd")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentAd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAdfs"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentAdfs(
        out Auth0.ManagementApi.UpdateConnectionRequestContentAdfs? value
    )
    {
        if (Type == "updateConnectionRequestContentAdfs")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentAdfs)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAmazon"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentAmazon(
        out Auth0.ManagementApi.UpdateConnectionRequestContentAmazon? value
    )
    {
        if (Type == "updateConnectionRequestContentAmazon")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentAmazon)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentApple"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentApple(
        out Auth0.ManagementApi.UpdateConnectionRequestContentApple? value
    )
    {
        if (Type == "updateConnectionRequestContentApple")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentApple)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentAuth0Oidc(
        out Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc? value
    )
    {
        if (Type == "updateConnectionRequestContentAuth0Oidc")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAuth0"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentAuth0(
        out Auth0.ManagementApi.UpdateConnectionRequestContentAuth0? value
    )
    {
        if (Type == "updateConnectionRequestContentAuth0")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentAuth0)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBaidu"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentBaidu(
        out Auth0.ManagementApi.UpdateConnectionRequestContentBaidu? value
    )
    {
        if (Type == "updateConnectionRequestContentBaidu")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentBaidu)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentBitbucket(
        out Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket? value
    )
    {
        if (Type == "updateConnectionRequestContentBitbucket")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBitly"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentBitly(
        out Auth0.ManagementApi.UpdateConnectionRequestContentBitly? value
    )
    {
        if (Type == "updateConnectionRequestContentBitly")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentBitly)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentBox"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentBox(
        out Auth0.ManagementApi.UpdateConnectionRequestContentBox? value
    )
    {
        if (Type == "updateConnectionRequestContentBox")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentBox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentCustom"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentCustom(
        out Auth0.ManagementApi.UpdateConnectionRequestContentCustom? value
    )
    {
        if (Type == "updateConnectionRequestContentCustom")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentCustom)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentDaccount"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentDaccount(
        out Auth0.ManagementApi.UpdateConnectionRequestContentDaccount? value
    )
    {
        if (Type == "updateConnectionRequestContentDaccount")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentDaccount)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentDropbox"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentDropbox(
        out Auth0.ManagementApi.UpdateConnectionRequestContentDropbox? value
    )
    {
        if (Type == "updateConnectionRequestContentDropbox")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentDropbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentDwolla"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentDwolla(
        out Auth0.ManagementApi.UpdateConnectionRequestContentDwolla? value
    )
    {
        if (Type == "updateConnectionRequestContentDwolla")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentDwolla)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentEmail"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentEmail(
        out Auth0.ManagementApi.UpdateConnectionRequestContentEmail? value
    )
    {
        if (Type == "updateConnectionRequestContentEmail")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentEmail)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentEvernoteSandbox(
        out Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox? value
    )
    {
        if (Type == "updateConnectionRequestContentEvernoteSandbox")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentEvernote"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentEvernote(
        out Auth0.ManagementApi.UpdateConnectionRequestContentEvernote? value
    )
    {
        if (Type == "updateConnectionRequestContentEvernote")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentEvernote)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentExact"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentExact(
        out Auth0.ManagementApi.UpdateConnectionRequestContentExact? value
    )
    {
        if (Type == "updateConnectionRequestContentExact")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentExact)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentFacebook"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentFacebook(
        out Auth0.ManagementApi.UpdateConnectionRequestContentFacebook? value
    )
    {
        if (Type == "updateConnectionRequestContentFacebook")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentFacebook)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentFitbit"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentFitbit(
        out Auth0.ManagementApi.UpdateConnectionRequestContentFitbit? value
    )
    {
        if (Type == "updateConnectionRequestContentFitbit")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentFitbit)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentGitHub"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentGitHub(
        out Auth0.ManagementApi.UpdateConnectionRequestContentGitHub? value
    )
    {
        if (Type == "updateConnectionRequestContentGitHub")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentGitHub)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentGoogleApps(
        out Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps? value
    )
    {
        if (Type == "updateConnectionRequestContentGoogleApps")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentGoogleOAuth2(
        out Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2? value
    )
    {
        if (Type == "updateConnectionRequestContentGoogleOAuth2")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentInstagram"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentInstagram(
        out Auth0.ManagementApi.UpdateConnectionRequestContentInstagram? value
    )
    {
        if (Type == "updateConnectionRequestContentInstagram")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentInstagram)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentIp"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentIp(
        out Auth0.ManagementApi.UpdateConnectionRequestContentIp? value
    )
    {
        if (Type == "updateConnectionRequestContentIp")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentIp)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentLine"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentLine(
        out Auth0.ManagementApi.UpdateConnectionRequestContentLine? value
    )
    {
        if (Type == "updateConnectionRequestContentLine")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentLine)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentLinkedin(
        out Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin? value
    )
    {
        if (Type == "updateConnectionRequestContentLinkedin")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentOAuth1(
        out Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1? value
    )
    {
        if (Type == "updateConnectionRequestContentOAuth1")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentOAuth2(
        out Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2? value
    )
    {
        if (Type == "updateConnectionRequestContentOAuth2")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOffice365"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentOffice365(
        out Auth0.ManagementApi.UpdateConnectionRequestContentOffice365? value
    )
    {
        if (Type == "updateConnectionRequestContentOffice365")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentOffice365)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOidc"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentOidc(
        out Auth0.ManagementApi.UpdateConnectionRequestContentOidc? value
    )
    {
        if (Type == "updateConnectionRequestContentOidc")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentOidc)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentOkta"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentOkta(
        out Auth0.ManagementApi.UpdateConnectionRequestContentOkta? value
    )
    {
        if (Type == "updateConnectionRequestContentOkta")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentOkta)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPaypal"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentPaypal(
        out Auth0.ManagementApi.UpdateConnectionRequestContentPaypal? value
    )
    {
        if (Type == "updateConnectionRequestContentPaypal")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentPaypal)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentPaypalSandbox(
        out Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox? value
    )
    {
        if (Type == "updateConnectionRequestContentPaypalSandbox")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentPingFederate(
        out Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate? value
    )
    {
        if (Type == "updateConnectionRequestContentPingFederate")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentPlanningCenter(
        out Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter? value
    )
    {
        if (Type == "updateConnectionRequestContentPlanningCenter")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSalesforceCommunity(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity? value
    )
    {
        if (Type == "updateConnectionRequestContentSalesforceCommunity")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSalesforceSandbox(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox? value
    )
    {
        if (Type == "updateConnectionRequestContentSalesforceSandbox")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSalesforce(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce? value
    )
    {
        if (Type == "updateConnectionRequestContentSalesforce")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSaml"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSaml(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSaml? value
    )
    {
        if (Type == "updateConnectionRequestContentSaml")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSaml)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSharepoint(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint? value
    )
    {
        if (Type == "updateConnectionRequestContentSharepoint")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentShopify"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentShopify(
        out Auth0.ManagementApi.UpdateConnectionRequestContentShopify? value
    )
    {
        if (Type == "updateConnectionRequestContentShopify")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentShopify)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentShop"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentShop(
        out Auth0.ManagementApi.UpdateConnectionRequestContentShop? value
    )
    {
        if (Type == "updateConnectionRequestContentShop")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentShop)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSms"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSms(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSms? value
    )
    {
        if (Type == "updateConnectionRequestContentSms")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSms)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentSoundcloud(
        out Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud? value
    )
    {
        if (Type == "updateConnectionRequestContentSoundcloud")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentThirtySevenSignals(
        out Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals? value
    )
    {
        if (Type == "updateConnectionRequestContentThirtySevenSignals")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentTwitter"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentTwitter(
        out Auth0.ManagementApi.UpdateConnectionRequestContentTwitter? value
    )
    {
        if (Type == "updateConnectionRequestContentTwitter")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentTwitter)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentUntappd"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentUntappd(
        out Auth0.ManagementApi.UpdateConnectionRequestContentUntappd? value
    )
    {
        if (Type == "updateConnectionRequestContentUntappd")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentUntappd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentVkontakte(
        out Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte? value
    )
    {
        if (Type == "updateConnectionRequestContentVkontakte")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentAzureAd(
        out Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd? value
    )
    {
        if (Type == "updateConnectionRequestContentAzureAd")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentWeibo"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentWeibo(
        out Auth0.ManagementApi.UpdateConnectionRequestContentWeibo? value
    )
    {
        if (Type == "updateConnectionRequestContentWeibo")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentWeibo)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentWindowsLive(
        out Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive? value
    )
    {
        if (Type == "updateConnectionRequestContentWindowsLive")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentWordpress"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentWordpress(
        out Auth0.ManagementApi.UpdateConnectionRequestContentWordpress? value
    )
    {
        if (Type == "updateConnectionRequestContentWordpress")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentWordpress)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentYahoo"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentYahoo(
        out Auth0.ManagementApi.UpdateConnectionRequestContentYahoo? value
    )
    {
        if (Type == "updateConnectionRequestContentYahoo")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentYahoo)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.UpdateConnectionRequestContentYandex"/> and returns true if successful.
    /// </summary>
    public bool TryGetUpdateConnectionRequestContentYandex(
        out Auth0.ManagementApi.UpdateConnectionRequestContentYandex? value
    )
    {
        if (Type == "updateConnectionRequestContentYandex")
        {
            value = (Auth0.ManagementApi.UpdateConnectionRequestContentYandex)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentAd,
            T
        > onUpdateConnectionRequestContentAd,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentAdfs,
            T
        > onUpdateConnectionRequestContentAdfs,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentAmazon,
            T
        > onUpdateConnectionRequestContentAmazon,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentApple,
            T
        > onUpdateConnectionRequestContentApple,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc,
            T
        > onUpdateConnectionRequestContentAuth0Oidc,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentAuth0,
            T
        > onUpdateConnectionRequestContentAuth0,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentBaidu,
            T
        > onUpdateConnectionRequestContentBaidu,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket,
            T
        > onUpdateConnectionRequestContentBitbucket,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentBitly,
            T
        > onUpdateConnectionRequestContentBitly,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentBox,
            T
        > onUpdateConnectionRequestContentBox,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentCustom,
            T
        > onUpdateConnectionRequestContentCustom,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentDaccount,
            T
        > onUpdateConnectionRequestContentDaccount,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentDropbox,
            T
        > onUpdateConnectionRequestContentDropbox,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentDwolla,
            T
        > onUpdateConnectionRequestContentDwolla,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentEmail,
            T
        > onUpdateConnectionRequestContentEmail,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox,
            T
        > onUpdateConnectionRequestContentEvernoteSandbox,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentEvernote,
            T
        > onUpdateConnectionRequestContentEvernote,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentExact,
            T
        > onUpdateConnectionRequestContentExact,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentFacebook,
            T
        > onUpdateConnectionRequestContentFacebook,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentFitbit,
            T
        > onUpdateConnectionRequestContentFitbit,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentGitHub,
            T
        > onUpdateConnectionRequestContentGitHub,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps,
            T
        > onUpdateConnectionRequestContentGoogleApps,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2,
            T
        > onUpdateConnectionRequestContentGoogleOAuth2,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentInstagram,
            T
        > onUpdateConnectionRequestContentInstagram,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentIp,
            T
        > onUpdateConnectionRequestContentIp,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentLine,
            T
        > onUpdateConnectionRequestContentLine,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin,
            T
        > onUpdateConnectionRequestContentLinkedin,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1,
            T
        > onUpdateConnectionRequestContentOAuth1,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2,
            T
        > onUpdateConnectionRequestContentOAuth2,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentOffice365,
            T
        > onUpdateConnectionRequestContentOffice365,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentOidc,
            T
        > onUpdateConnectionRequestContentOidc,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentOkta,
            T
        > onUpdateConnectionRequestContentOkta,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentPaypal,
            T
        > onUpdateConnectionRequestContentPaypal,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox,
            T
        > onUpdateConnectionRequestContentPaypalSandbox,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate,
            T
        > onUpdateConnectionRequestContentPingFederate,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter,
            T
        > onUpdateConnectionRequestContentPlanningCenter,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity,
            T
        > onUpdateConnectionRequestContentSalesforceCommunity,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox,
            T
        > onUpdateConnectionRequestContentSalesforceSandbox,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce,
            T
        > onUpdateConnectionRequestContentSalesforce,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSaml,
            T
        > onUpdateConnectionRequestContentSaml,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint,
            T
        > onUpdateConnectionRequestContentSharepoint,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentShopify,
            T
        > onUpdateConnectionRequestContentShopify,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentShop,
            T
        > onUpdateConnectionRequestContentShop,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSms,
            T
        > onUpdateConnectionRequestContentSms,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud,
            T
        > onUpdateConnectionRequestContentSoundcloud,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals,
            T
        > onUpdateConnectionRequestContentThirtySevenSignals,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentTwitter,
            T
        > onUpdateConnectionRequestContentTwitter,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentUntappd,
            T
        > onUpdateConnectionRequestContentUntappd,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte,
            T
        > onUpdateConnectionRequestContentVkontakte,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd,
            T
        > onUpdateConnectionRequestContentAzureAd,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentWeibo,
            T
        > onUpdateConnectionRequestContentWeibo,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive,
            T
        > onUpdateConnectionRequestContentWindowsLive,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentWordpress,
            T
        > onUpdateConnectionRequestContentWordpress,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentYahoo,
            T
        > onUpdateConnectionRequestContentYahoo,
        Func<
            Auth0.ManagementApi.UpdateConnectionRequestContentYandex,
            T
        > onUpdateConnectionRequestContentYandex
    )
    {
        return Type switch
        {
            "updateConnectionRequestContentAd" => onUpdateConnectionRequestContentAd(
                AsUpdateConnectionRequestContentAd()
            ),
            "updateConnectionRequestContentAdfs" => onUpdateConnectionRequestContentAdfs(
                AsUpdateConnectionRequestContentAdfs()
            ),
            "updateConnectionRequestContentAmazon" => onUpdateConnectionRequestContentAmazon(
                AsUpdateConnectionRequestContentAmazon()
            ),
            "updateConnectionRequestContentApple" => onUpdateConnectionRequestContentApple(
                AsUpdateConnectionRequestContentApple()
            ),
            "updateConnectionRequestContentAuth0Oidc" => onUpdateConnectionRequestContentAuth0Oidc(
                AsUpdateConnectionRequestContentAuth0Oidc()
            ),
            "updateConnectionRequestContentAuth0" => onUpdateConnectionRequestContentAuth0(
                AsUpdateConnectionRequestContentAuth0()
            ),
            "updateConnectionRequestContentBaidu" => onUpdateConnectionRequestContentBaidu(
                AsUpdateConnectionRequestContentBaidu()
            ),
            "updateConnectionRequestContentBitbucket" => onUpdateConnectionRequestContentBitbucket(
                AsUpdateConnectionRequestContentBitbucket()
            ),
            "updateConnectionRequestContentBitly" => onUpdateConnectionRequestContentBitly(
                AsUpdateConnectionRequestContentBitly()
            ),
            "updateConnectionRequestContentBox" => onUpdateConnectionRequestContentBox(
                AsUpdateConnectionRequestContentBox()
            ),
            "updateConnectionRequestContentCustom" => onUpdateConnectionRequestContentCustom(
                AsUpdateConnectionRequestContentCustom()
            ),
            "updateConnectionRequestContentDaccount" => onUpdateConnectionRequestContentDaccount(
                AsUpdateConnectionRequestContentDaccount()
            ),
            "updateConnectionRequestContentDropbox" => onUpdateConnectionRequestContentDropbox(
                AsUpdateConnectionRequestContentDropbox()
            ),
            "updateConnectionRequestContentDwolla" => onUpdateConnectionRequestContentDwolla(
                AsUpdateConnectionRequestContentDwolla()
            ),
            "updateConnectionRequestContentEmail" => onUpdateConnectionRequestContentEmail(
                AsUpdateConnectionRequestContentEmail()
            ),
            "updateConnectionRequestContentEvernoteSandbox" =>
                onUpdateConnectionRequestContentEvernoteSandbox(
                    AsUpdateConnectionRequestContentEvernoteSandbox()
                ),
            "updateConnectionRequestContentEvernote" => onUpdateConnectionRequestContentEvernote(
                AsUpdateConnectionRequestContentEvernote()
            ),
            "updateConnectionRequestContentExact" => onUpdateConnectionRequestContentExact(
                AsUpdateConnectionRequestContentExact()
            ),
            "updateConnectionRequestContentFacebook" => onUpdateConnectionRequestContentFacebook(
                AsUpdateConnectionRequestContentFacebook()
            ),
            "updateConnectionRequestContentFitbit" => onUpdateConnectionRequestContentFitbit(
                AsUpdateConnectionRequestContentFitbit()
            ),
            "updateConnectionRequestContentGitHub" => onUpdateConnectionRequestContentGitHub(
                AsUpdateConnectionRequestContentGitHub()
            ),
            "updateConnectionRequestContentGoogleApps" =>
                onUpdateConnectionRequestContentGoogleApps(
                    AsUpdateConnectionRequestContentGoogleApps()
                ),
            "updateConnectionRequestContentGoogleOAuth2" =>
                onUpdateConnectionRequestContentGoogleOAuth2(
                    AsUpdateConnectionRequestContentGoogleOAuth2()
                ),
            "updateConnectionRequestContentInstagram" => onUpdateConnectionRequestContentInstagram(
                AsUpdateConnectionRequestContentInstagram()
            ),
            "updateConnectionRequestContentIp" => onUpdateConnectionRequestContentIp(
                AsUpdateConnectionRequestContentIp()
            ),
            "updateConnectionRequestContentLine" => onUpdateConnectionRequestContentLine(
                AsUpdateConnectionRequestContentLine()
            ),
            "updateConnectionRequestContentLinkedin" => onUpdateConnectionRequestContentLinkedin(
                AsUpdateConnectionRequestContentLinkedin()
            ),
            "updateConnectionRequestContentOAuth1" => onUpdateConnectionRequestContentOAuth1(
                AsUpdateConnectionRequestContentOAuth1()
            ),
            "updateConnectionRequestContentOAuth2" => onUpdateConnectionRequestContentOAuth2(
                AsUpdateConnectionRequestContentOAuth2()
            ),
            "updateConnectionRequestContentOffice365" => onUpdateConnectionRequestContentOffice365(
                AsUpdateConnectionRequestContentOffice365()
            ),
            "updateConnectionRequestContentOidc" => onUpdateConnectionRequestContentOidc(
                AsUpdateConnectionRequestContentOidc()
            ),
            "updateConnectionRequestContentOkta" => onUpdateConnectionRequestContentOkta(
                AsUpdateConnectionRequestContentOkta()
            ),
            "updateConnectionRequestContentPaypal" => onUpdateConnectionRequestContentPaypal(
                AsUpdateConnectionRequestContentPaypal()
            ),
            "updateConnectionRequestContentPaypalSandbox" =>
                onUpdateConnectionRequestContentPaypalSandbox(
                    AsUpdateConnectionRequestContentPaypalSandbox()
                ),
            "updateConnectionRequestContentPingFederate" =>
                onUpdateConnectionRequestContentPingFederate(
                    AsUpdateConnectionRequestContentPingFederate()
                ),
            "updateConnectionRequestContentPlanningCenter" =>
                onUpdateConnectionRequestContentPlanningCenter(
                    AsUpdateConnectionRequestContentPlanningCenter()
                ),
            "updateConnectionRequestContentSalesforceCommunity" =>
                onUpdateConnectionRequestContentSalesforceCommunity(
                    AsUpdateConnectionRequestContentSalesforceCommunity()
                ),
            "updateConnectionRequestContentSalesforceSandbox" =>
                onUpdateConnectionRequestContentSalesforceSandbox(
                    AsUpdateConnectionRequestContentSalesforceSandbox()
                ),
            "updateConnectionRequestContentSalesforce" =>
                onUpdateConnectionRequestContentSalesforce(
                    AsUpdateConnectionRequestContentSalesforce()
                ),
            "updateConnectionRequestContentSaml" => onUpdateConnectionRequestContentSaml(
                AsUpdateConnectionRequestContentSaml()
            ),
            "updateConnectionRequestContentSharepoint" =>
                onUpdateConnectionRequestContentSharepoint(
                    AsUpdateConnectionRequestContentSharepoint()
                ),
            "updateConnectionRequestContentShopify" => onUpdateConnectionRequestContentShopify(
                AsUpdateConnectionRequestContentShopify()
            ),
            "updateConnectionRequestContentShop" => onUpdateConnectionRequestContentShop(
                AsUpdateConnectionRequestContentShop()
            ),
            "updateConnectionRequestContentSms" => onUpdateConnectionRequestContentSms(
                AsUpdateConnectionRequestContentSms()
            ),
            "updateConnectionRequestContentSoundcloud" =>
                onUpdateConnectionRequestContentSoundcloud(
                    AsUpdateConnectionRequestContentSoundcloud()
                ),
            "updateConnectionRequestContentThirtySevenSignals" =>
                onUpdateConnectionRequestContentThirtySevenSignals(
                    AsUpdateConnectionRequestContentThirtySevenSignals()
                ),
            "updateConnectionRequestContentTwitter" => onUpdateConnectionRequestContentTwitter(
                AsUpdateConnectionRequestContentTwitter()
            ),
            "updateConnectionRequestContentUntappd" => onUpdateConnectionRequestContentUntappd(
                AsUpdateConnectionRequestContentUntappd()
            ),
            "updateConnectionRequestContentVkontakte" => onUpdateConnectionRequestContentVkontakte(
                AsUpdateConnectionRequestContentVkontakte()
            ),
            "updateConnectionRequestContentAzureAd" => onUpdateConnectionRequestContentAzureAd(
                AsUpdateConnectionRequestContentAzureAd()
            ),
            "updateConnectionRequestContentWeibo" => onUpdateConnectionRequestContentWeibo(
                AsUpdateConnectionRequestContentWeibo()
            ),
            "updateConnectionRequestContentWindowsLive" =>
                onUpdateConnectionRequestContentWindowsLive(
                    AsUpdateConnectionRequestContentWindowsLive()
                ),
            "updateConnectionRequestContentWordpress" => onUpdateConnectionRequestContentWordpress(
                AsUpdateConnectionRequestContentWordpress()
            ),
            "updateConnectionRequestContentYahoo" => onUpdateConnectionRequestContentYahoo(
                AsUpdateConnectionRequestContentYahoo()
            ),
            "updateConnectionRequestContentYandex" => onUpdateConnectionRequestContentYandex(
                AsUpdateConnectionRequestContentYandex()
            ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentAd> onUpdateConnectionRequestContentAd,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentAdfs> onUpdateConnectionRequestContentAdfs,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentAmazon> onUpdateConnectionRequestContentAmazon,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentApple> onUpdateConnectionRequestContentApple,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc> onUpdateConnectionRequestContentAuth0Oidc,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentAuth0> onUpdateConnectionRequestContentAuth0,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentBaidu> onUpdateConnectionRequestContentBaidu,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket> onUpdateConnectionRequestContentBitbucket,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentBitly> onUpdateConnectionRequestContentBitly,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentBox> onUpdateConnectionRequestContentBox,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentCustom> onUpdateConnectionRequestContentCustom,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentDaccount> onUpdateConnectionRequestContentDaccount,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentDropbox> onUpdateConnectionRequestContentDropbox,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentDwolla> onUpdateConnectionRequestContentDwolla,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentEmail> onUpdateConnectionRequestContentEmail,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox> onUpdateConnectionRequestContentEvernoteSandbox,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentEvernote> onUpdateConnectionRequestContentEvernote,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentExact> onUpdateConnectionRequestContentExact,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentFacebook> onUpdateConnectionRequestContentFacebook,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentFitbit> onUpdateConnectionRequestContentFitbit,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentGitHub> onUpdateConnectionRequestContentGitHub,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps> onUpdateConnectionRequestContentGoogleApps,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2> onUpdateConnectionRequestContentGoogleOAuth2,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentInstagram> onUpdateConnectionRequestContentInstagram,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentIp> onUpdateConnectionRequestContentIp,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentLine> onUpdateConnectionRequestContentLine,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin> onUpdateConnectionRequestContentLinkedin,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1> onUpdateConnectionRequestContentOAuth1,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2> onUpdateConnectionRequestContentOAuth2,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentOffice365> onUpdateConnectionRequestContentOffice365,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentOidc> onUpdateConnectionRequestContentOidc,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentOkta> onUpdateConnectionRequestContentOkta,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentPaypal> onUpdateConnectionRequestContentPaypal,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox> onUpdateConnectionRequestContentPaypalSandbox,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate> onUpdateConnectionRequestContentPingFederate,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter> onUpdateConnectionRequestContentPlanningCenter,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity> onUpdateConnectionRequestContentSalesforceCommunity,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox> onUpdateConnectionRequestContentSalesforceSandbox,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce> onUpdateConnectionRequestContentSalesforce,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSaml> onUpdateConnectionRequestContentSaml,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint> onUpdateConnectionRequestContentSharepoint,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentShopify> onUpdateConnectionRequestContentShopify,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentShop> onUpdateConnectionRequestContentShop,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSms> onUpdateConnectionRequestContentSms,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud> onUpdateConnectionRequestContentSoundcloud,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals> onUpdateConnectionRequestContentThirtySevenSignals,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentTwitter> onUpdateConnectionRequestContentTwitter,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentUntappd> onUpdateConnectionRequestContentUntappd,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte> onUpdateConnectionRequestContentVkontakte,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd> onUpdateConnectionRequestContentAzureAd,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentWeibo> onUpdateConnectionRequestContentWeibo,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive> onUpdateConnectionRequestContentWindowsLive,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentWordpress> onUpdateConnectionRequestContentWordpress,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentYahoo> onUpdateConnectionRequestContentYahoo,
        global::System.Action<Auth0.ManagementApi.UpdateConnectionRequestContentYandex> onUpdateConnectionRequestContentYandex
    )
    {
        switch (Type)
        {
            case "updateConnectionRequestContentAd":
                onUpdateConnectionRequestContentAd(AsUpdateConnectionRequestContentAd());
                break;
            case "updateConnectionRequestContentAdfs":
                onUpdateConnectionRequestContentAdfs(AsUpdateConnectionRequestContentAdfs());
                break;
            case "updateConnectionRequestContentAmazon":
                onUpdateConnectionRequestContentAmazon(AsUpdateConnectionRequestContentAmazon());
                break;
            case "updateConnectionRequestContentApple":
                onUpdateConnectionRequestContentApple(AsUpdateConnectionRequestContentApple());
                break;
            case "updateConnectionRequestContentAuth0Oidc":
                onUpdateConnectionRequestContentAuth0Oidc(
                    AsUpdateConnectionRequestContentAuth0Oidc()
                );
                break;
            case "updateConnectionRequestContentAuth0":
                onUpdateConnectionRequestContentAuth0(AsUpdateConnectionRequestContentAuth0());
                break;
            case "updateConnectionRequestContentBaidu":
                onUpdateConnectionRequestContentBaidu(AsUpdateConnectionRequestContentBaidu());
                break;
            case "updateConnectionRequestContentBitbucket":
                onUpdateConnectionRequestContentBitbucket(
                    AsUpdateConnectionRequestContentBitbucket()
                );
                break;
            case "updateConnectionRequestContentBitly":
                onUpdateConnectionRequestContentBitly(AsUpdateConnectionRequestContentBitly());
                break;
            case "updateConnectionRequestContentBox":
                onUpdateConnectionRequestContentBox(AsUpdateConnectionRequestContentBox());
                break;
            case "updateConnectionRequestContentCustom":
                onUpdateConnectionRequestContentCustom(AsUpdateConnectionRequestContentCustom());
                break;
            case "updateConnectionRequestContentDaccount":
                onUpdateConnectionRequestContentDaccount(
                    AsUpdateConnectionRequestContentDaccount()
                );
                break;
            case "updateConnectionRequestContentDropbox":
                onUpdateConnectionRequestContentDropbox(AsUpdateConnectionRequestContentDropbox());
                break;
            case "updateConnectionRequestContentDwolla":
                onUpdateConnectionRequestContentDwolla(AsUpdateConnectionRequestContentDwolla());
                break;
            case "updateConnectionRequestContentEmail":
                onUpdateConnectionRequestContentEmail(AsUpdateConnectionRequestContentEmail());
                break;
            case "updateConnectionRequestContentEvernoteSandbox":
                onUpdateConnectionRequestContentEvernoteSandbox(
                    AsUpdateConnectionRequestContentEvernoteSandbox()
                );
                break;
            case "updateConnectionRequestContentEvernote":
                onUpdateConnectionRequestContentEvernote(
                    AsUpdateConnectionRequestContentEvernote()
                );
                break;
            case "updateConnectionRequestContentExact":
                onUpdateConnectionRequestContentExact(AsUpdateConnectionRequestContentExact());
                break;
            case "updateConnectionRequestContentFacebook":
                onUpdateConnectionRequestContentFacebook(
                    AsUpdateConnectionRequestContentFacebook()
                );
                break;
            case "updateConnectionRequestContentFitbit":
                onUpdateConnectionRequestContentFitbit(AsUpdateConnectionRequestContentFitbit());
                break;
            case "updateConnectionRequestContentGitHub":
                onUpdateConnectionRequestContentGitHub(AsUpdateConnectionRequestContentGitHub());
                break;
            case "updateConnectionRequestContentGoogleApps":
                onUpdateConnectionRequestContentGoogleApps(
                    AsUpdateConnectionRequestContentGoogleApps()
                );
                break;
            case "updateConnectionRequestContentGoogleOAuth2":
                onUpdateConnectionRequestContentGoogleOAuth2(
                    AsUpdateConnectionRequestContentGoogleOAuth2()
                );
                break;
            case "updateConnectionRequestContentInstagram":
                onUpdateConnectionRequestContentInstagram(
                    AsUpdateConnectionRequestContentInstagram()
                );
                break;
            case "updateConnectionRequestContentIp":
                onUpdateConnectionRequestContentIp(AsUpdateConnectionRequestContentIp());
                break;
            case "updateConnectionRequestContentLine":
                onUpdateConnectionRequestContentLine(AsUpdateConnectionRequestContentLine());
                break;
            case "updateConnectionRequestContentLinkedin":
                onUpdateConnectionRequestContentLinkedin(
                    AsUpdateConnectionRequestContentLinkedin()
                );
                break;
            case "updateConnectionRequestContentOAuth1":
                onUpdateConnectionRequestContentOAuth1(AsUpdateConnectionRequestContentOAuth1());
                break;
            case "updateConnectionRequestContentOAuth2":
                onUpdateConnectionRequestContentOAuth2(AsUpdateConnectionRequestContentOAuth2());
                break;
            case "updateConnectionRequestContentOffice365":
                onUpdateConnectionRequestContentOffice365(
                    AsUpdateConnectionRequestContentOffice365()
                );
                break;
            case "updateConnectionRequestContentOidc":
                onUpdateConnectionRequestContentOidc(AsUpdateConnectionRequestContentOidc());
                break;
            case "updateConnectionRequestContentOkta":
                onUpdateConnectionRequestContentOkta(AsUpdateConnectionRequestContentOkta());
                break;
            case "updateConnectionRequestContentPaypal":
                onUpdateConnectionRequestContentPaypal(AsUpdateConnectionRequestContentPaypal());
                break;
            case "updateConnectionRequestContentPaypalSandbox":
                onUpdateConnectionRequestContentPaypalSandbox(
                    AsUpdateConnectionRequestContentPaypalSandbox()
                );
                break;
            case "updateConnectionRequestContentPingFederate":
                onUpdateConnectionRequestContentPingFederate(
                    AsUpdateConnectionRequestContentPingFederate()
                );
                break;
            case "updateConnectionRequestContentPlanningCenter":
                onUpdateConnectionRequestContentPlanningCenter(
                    AsUpdateConnectionRequestContentPlanningCenter()
                );
                break;
            case "updateConnectionRequestContentSalesforceCommunity":
                onUpdateConnectionRequestContentSalesforceCommunity(
                    AsUpdateConnectionRequestContentSalesforceCommunity()
                );
                break;
            case "updateConnectionRequestContentSalesforceSandbox":
                onUpdateConnectionRequestContentSalesforceSandbox(
                    AsUpdateConnectionRequestContentSalesforceSandbox()
                );
                break;
            case "updateConnectionRequestContentSalesforce":
                onUpdateConnectionRequestContentSalesforce(
                    AsUpdateConnectionRequestContentSalesforce()
                );
                break;
            case "updateConnectionRequestContentSaml":
                onUpdateConnectionRequestContentSaml(AsUpdateConnectionRequestContentSaml());
                break;
            case "updateConnectionRequestContentSharepoint":
                onUpdateConnectionRequestContentSharepoint(
                    AsUpdateConnectionRequestContentSharepoint()
                );
                break;
            case "updateConnectionRequestContentShopify":
                onUpdateConnectionRequestContentShopify(AsUpdateConnectionRequestContentShopify());
                break;
            case "updateConnectionRequestContentShop":
                onUpdateConnectionRequestContentShop(AsUpdateConnectionRequestContentShop());
                break;
            case "updateConnectionRequestContentSms":
                onUpdateConnectionRequestContentSms(AsUpdateConnectionRequestContentSms());
                break;
            case "updateConnectionRequestContentSoundcloud":
                onUpdateConnectionRequestContentSoundcloud(
                    AsUpdateConnectionRequestContentSoundcloud()
                );
                break;
            case "updateConnectionRequestContentThirtySevenSignals":
                onUpdateConnectionRequestContentThirtySevenSignals(
                    AsUpdateConnectionRequestContentThirtySevenSignals()
                );
                break;
            case "updateConnectionRequestContentTwitter":
                onUpdateConnectionRequestContentTwitter(AsUpdateConnectionRequestContentTwitter());
                break;
            case "updateConnectionRequestContentUntappd":
                onUpdateConnectionRequestContentUntappd(AsUpdateConnectionRequestContentUntappd());
                break;
            case "updateConnectionRequestContentVkontakte":
                onUpdateConnectionRequestContentVkontakte(
                    AsUpdateConnectionRequestContentVkontakte()
                );
                break;
            case "updateConnectionRequestContentAzureAd":
                onUpdateConnectionRequestContentAzureAd(AsUpdateConnectionRequestContentAzureAd());
                break;
            case "updateConnectionRequestContentWeibo":
                onUpdateConnectionRequestContentWeibo(AsUpdateConnectionRequestContentWeibo());
                break;
            case "updateConnectionRequestContentWindowsLive":
                onUpdateConnectionRequestContentWindowsLive(
                    AsUpdateConnectionRequestContentWindowsLive()
                );
                break;
            case "updateConnectionRequestContentWordpress":
                onUpdateConnectionRequestContentWordpress(
                    AsUpdateConnectionRequestContentWordpress()
                );
                break;
            case "updateConnectionRequestContentYahoo":
                onUpdateConnectionRequestContentYahoo(AsUpdateConnectionRequestContentYahoo());
                break;
            case "updateConnectionRequestContentYandex":
                onUpdateConnectionRequestContentYandex(AsUpdateConnectionRequestContentYandex());
                break;
            default:
                throw new ManagementException($"Unknown union type: {Type}");
        }
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = Type.GetHashCode();
            if (Value != null)
            {
                hashCode = (hashCode * 397) ^ Value.GetHashCode();
            }
            return hashCode;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not UpdateConnectionRequestContent other)
            return false;

        // Compare type discriminators
        if (Type != other.Type)
            return false;

        // Compare values using EqualityComparer for deep comparison
        return System.Collections.Generic.EqualityComparer<object?>.Default.Equals(
            Value,
            other.Value
        );
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentAd value
    ) => new("updateConnectionRequestContentAd", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentAdfs value
    ) => new("updateConnectionRequestContentAdfs", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentAmazon value
    ) => new("updateConnectionRequestContentAmazon", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentApple value
    ) => new("updateConnectionRequestContentApple", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc value
    ) => new("updateConnectionRequestContentAuth0Oidc", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentAuth0 value
    ) => new("updateConnectionRequestContentAuth0", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentBaidu value
    ) => new("updateConnectionRequestContentBaidu", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket value
    ) => new("updateConnectionRequestContentBitbucket", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentBitly value
    ) => new("updateConnectionRequestContentBitly", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentBox value
    ) => new("updateConnectionRequestContentBox", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentCustom value
    ) => new("updateConnectionRequestContentCustom", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentDaccount value
    ) => new("updateConnectionRequestContentDaccount", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentDropbox value
    ) => new("updateConnectionRequestContentDropbox", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentDwolla value
    ) => new("updateConnectionRequestContentDwolla", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentEmail value
    ) => new("updateConnectionRequestContentEmail", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox value
    ) => new("updateConnectionRequestContentEvernoteSandbox", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentEvernote value
    ) => new("updateConnectionRequestContentEvernote", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentExact value
    ) => new("updateConnectionRequestContentExact", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentFacebook value
    ) => new("updateConnectionRequestContentFacebook", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentFitbit value
    ) => new("updateConnectionRequestContentFitbit", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentGitHub value
    ) => new("updateConnectionRequestContentGitHub", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps value
    ) => new("updateConnectionRequestContentGoogleApps", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2 value
    ) => new("updateConnectionRequestContentGoogleOAuth2", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentInstagram value
    ) => new("updateConnectionRequestContentInstagram", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentIp value
    ) => new("updateConnectionRequestContentIp", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentLine value
    ) => new("updateConnectionRequestContentLine", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin value
    ) => new("updateConnectionRequestContentLinkedin", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1 value
    ) => new("updateConnectionRequestContentOAuth1", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2 value
    ) => new("updateConnectionRequestContentOAuth2", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentOffice365 value
    ) => new("updateConnectionRequestContentOffice365", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentOidc value
    ) => new("updateConnectionRequestContentOidc", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentOkta value
    ) => new("updateConnectionRequestContentOkta", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentPaypal value
    ) => new("updateConnectionRequestContentPaypal", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox value
    ) => new("updateConnectionRequestContentPaypalSandbox", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate value
    ) => new("updateConnectionRequestContentPingFederate", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter value
    ) => new("updateConnectionRequestContentPlanningCenter", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity value
    ) => new("updateConnectionRequestContentSalesforceCommunity", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox value
    ) => new("updateConnectionRequestContentSalesforceSandbox", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce value
    ) => new("updateConnectionRequestContentSalesforce", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSaml value
    ) => new("updateConnectionRequestContentSaml", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint value
    ) => new("updateConnectionRequestContentSharepoint", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentShopify value
    ) => new("updateConnectionRequestContentShopify", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentShop value
    ) => new("updateConnectionRequestContentShop", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSms value
    ) => new("updateConnectionRequestContentSms", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud value
    ) => new("updateConnectionRequestContentSoundcloud", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals value
    ) => new("updateConnectionRequestContentThirtySevenSignals", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentTwitter value
    ) => new("updateConnectionRequestContentTwitter", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentUntappd value
    ) => new("updateConnectionRequestContentUntappd", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte value
    ) => new("updateConnectionRequestContentVkontakte", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd value
    ) => new("updateConnectionRequestContentAzureAd", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentWeibo value
    ) => new("updateConnectionRequestContentWeibo", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive value
    ) => new("updateConnectionRequestContentWindowsLive", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentWordpress value
    ) => new("updateConnectionRequestContentWordpress", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentYahoo value
    ) => new("updateConnectionRequestContentYahoo", value);

    public static implicit operator UpdateConnectionRequestContent(
        Auth0.ManagementApi.UpdateConnectionRequestContentYandex value
    ) => new("updateConnectionRequestContentYandex", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<UpdateConnectionRequestContent>
    {
        public override UpdateConnectionRequestContent? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    (
                        "updateConnectionRequestContentAd",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentAd)
                    ),
                    (
                        "updateConnectionRequestContentAdfs",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentAdfs)
                    ),
                    (
                        "updateConnectionRequestContentAmazon",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentAmazon)
                    ),
                    (
                        "updateConnectionRequestContentApple",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentApple)
                    ),
                    (
                        "updateConnectionRequestContentAuth0Oidc",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentAuth0Oidc)
                    ),
                    (
                        "updateConnectionRequestContentAuth0",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentAuth0)
                    ),
                    (
                        "updateConnectionRequestContentBaidu",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentBaidu)
                    ),
                    (
                        "updateConnectionRequestContentBitbucket",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentBitbucket)
                    ),
                    (
                        "updateConnectionRequestContentBitly",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentBitly)
                    ),
                    (
                        "updateConnectionRequestContentBox",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentBox)
                    ),
                    (
                        "updateConnectionRequestContentCustom",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentCustom)
                    ),
                    (
                        "updateConnectionRequestContentDaccount",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentDaccount)
                    ),
                    (
                        "updateConnectionRequestContentDropbox",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentDropbox)
                    ),
                    (
                        "updateConnectionRequestContentDwolla",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentDwolla)
                    ),
                    (
                        "updateConnectionRequestContentEmail",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentEmail)
                    ),
                    (
                        "updateConnectionRequestContentEvernoteSandbox",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentEvernoteSandbox)
                    ),
                    (
                        "updateConnectionRequestContentEvernote",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentEvernote)
                    ),
                    (
                        "updateConnectionRequestContentExact",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentExact)
                    ),
                    (
                        "updateConnectionRequestContentFacebook",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentFacebook)
                    ),
                    (
                        "updateConnectionRequestContentFitbit",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentFitbit)
                    ),
                    (
                        "updateConnectionRequestContentGitHub",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentGitHub)
                    ),
                    (
                        "updateConnectionRequestContentGoogleApps",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentGoogleApps)
                    ),
                    (
                        "updateConnectionRequestContentGoogleOAuth2",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentGoogleOAuth2)
                    ),
                    (
                        "updateConnectionRequestContentInstagram",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentInstagram)
                    ),
                    (
                        "updateConnectionRequestContentIp",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentIp)
                    ),
                    (
                        "updateConnectionRequestContentLine",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentLine)
                    ),
                    (
                        "updateConnectionRequestContentLinkedin",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentLinkedin)
                    ),
                    (
                        "updateConnectionRequestContentOAuth1",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentOAuth1)
                    ),
                    (
                        "updateConnectionRequestContentOAuth2",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentOAuth2)
                    ),
                    (
                        "updateConnectionRequestContentOffice365",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentOffice365)
                    ),
                    (
                        "updateConnectionRequestContentOidc",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentOidc)
                    ),
                    (
                        "updateConnectionRequestContentOkta",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentOkta)
                    ),
                    (
                        "updateConnectionRequestContentPaypal",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentPaypal)
                    ),
                    (
                        "updateConnectionRequestContentPaypalSandbox",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentPaypalSandbox)
                    ),
                    (
                        "updateConnectionRequestContentPingFederate",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentPingFederate)
                    ),
                    (
                        "updateConnectionRequestContentPlanningCenter",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentPlanningCenter)
                    ),
                    (
                        "updateConnectionRequestContentSalesforceCommunity",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceCommunity)
                    ),
                    (
                        "updateConnectionRequestContentSalesforceSandbox",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSalesforceSandbox)
                    ),
                    (
                        "updateConnectionRequestContentSalesforce",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSalesforce)
                    ),
                    (
                        "updateConnectionRequestContentSaml",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSaml)
                    ),
                    (
                        "updateConnectionRequestContentSharepoint",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSharepoint)
                    ),
                    (
                        "updateConnectionRequestContentShopify",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentShopify)
                    ),
                    (
                        "updateConnectionRequestContentShop",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentShop)
                    ),
                    (
                        "updateConnectionRequestContentSms",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSms)
                    ),
                    (
                        "updateConnectionRequestContentSoundcloud",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentSoundcloud)
                    ),
                    (
                        "updateConnectionRequestContentThirtySevenSignals",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentThirtySevenSignals)
                    ),
                    (
                        "updateConnectionRequestContentTwitter",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentTwitter)
                    ),
                    (
                        "updateConnectionRequestContentUntappd",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentUntappd)
                    ),
                    (
                        "updateConnectionRequestContentVkontakte",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentVkontakte)
                    ),
                    (
                        "updateConnectionRequestContentAzureAd",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentAzureAd)
                    ),
                    (
                        "updateConnectionRequestContentWeibo",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentWeibo)
                    ),
                    (
                        "updateConnectionRequestContentWindowsLive",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentWindowsLive)
                    ),
                    (
                        "updateConnectionRequestContentWordpress",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentWordpress)
                    ),
                    (
                        "updateConnectionRequestContentYahoo",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentYahoo)
                    ),
                    (
                        "updateConnectionRequestContentYandex",
                        typeof(Auth0.ManagementApi.UpdateConnectionRequestContentYandex)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            UpdateConnectionRequestContent result = new(key, value);
                            return result;
                        }
                    }
                    catch (JsonException)
                    {
                        // Try next type;
                    }
                }
            }

            throw new JsonException(
                $"Cannot deserialize JSON token {reader.TokenType} into UpdateConnectionRequestContent"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateConnectionRequestContent value,
            JsonSerializerOptions options
        )
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            value.Visit(
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override UpdateConnectionRequestContent ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            UpdateConnectionRequestContent result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateConnectionRequestContent value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
