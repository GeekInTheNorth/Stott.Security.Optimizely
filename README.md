# Stott Security

[![Platform](https://img.shields.io/badge/Platform-.NET%206--10-blue.svg?style=flat)](https://docs.microsoft.com/en-us/dotnet/)
[![Platform](https://img.shields.io/badge/Optimizely-%2012%2C13-blue.svg?style=flat)](http://world.episerver.com/cms/)
[![GitHub](https://img.shields.io/github/license/GeekInTheNorth/Stott.Security.Optimizely)](https://github.com/GeekInTheNorth/Stott.Security.Optimizely/blob/main/LICENSE.txt)
![GitHub Workflow Status](https://img.shields.io/github/actions/workflow/status/GeekInTheNorth/Stott.Security.Optimizely/dotnet.yml?branch=main)
![Nuget](https://img.shields.io/nuget/v/Stott.Security.Optimizely)

Stott.Security.Optimizely is a security header editor for Optimizely CMS 12 and CMS 13 that provides the user with the ability to define the Content Security Policy (CSP), Cross-origin Resource Sharing (CORS), Permissions Policy and other response headers.  What makes this module unique in terms of Content Security Policy management is that users are presented with the ability to define a source and to select the permissions for that source. e.g. can https://www.example.com be used a script source, can it contain the current site in an iFrame, etc.

If you have any questions, please feel free to start up a new discussion over on the [Discussions](https://github.com/GeekInTheNorth/Stott.Security.Optimizely/discussions) section for this repo.

Stott Security is a completely free module, proudly offered under the [MIT License](./LICENSE.txt). If you enjoy using it and want to show your support, consider buying me a coffee! ☕️

<a href="https://www.buymeacoffee.com/markstott" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-blue.png" alt="Buy Me A Coffee" style="height: 60px !important;width: 217px !important;" ></a>

[![Stott Security Articles](https://www.stott.pro/assets/stott-security-cta.png)](https://www.stott.pro/article/list/stott-security)

## Upgrading from CMS 12 to CMS 13

Optimizely CMS 13 introduces Applications in place of Sites, with a shift from GUID-based identifiers to string-based keys. This change breaks the direct relationship with existing configurations and requires structural updates to how data is stored.

To simplify migration, version 7 uses a new set of database tables rather than attempting to deal with conflicts between CMS 12 and CMS 13 versions. As a result, users will need to reconfigure the security headers when upgrading.  It is recommended that you use the built-in Import/Export functionality to carry settings across from CMS 12 to CMS 13.

## Key Features

### 🛡️ Content Security Policy

- **User Friendly Interface:** Manage individual domains and what permissions you grant them on a domain by domain basis.
- **Searchable:** Search by domain or filter by permission to fully understand what permissions have been granted.
- **Extensible Configuration:** Sources can be defined at a Global, Application, Host and even page level.  Allowing you to layer your CSP according to your requirements
- **Reporting:** Supporting internal and external reporting endpoints, understand violations either directly within the add-on or in a third party service.
- **Violation Handling:** Add blocked domains straight into your CSP straight from the violation report screen
- **Agency Allow List:** Automatically update your Content Security Policies across multiple instances based on a centrally managed allow list.
- **Supports Nonce:** Supports nonce attributes on script and style tags. Automatically applied for traditional CMS pages, must be applied in UI code for Headless solutions.

### 🔐 Permission Policy

- **User Friendly Interface:** Manage individual directives in an easy-to-use interface.
- **Searchable:** Search by domain or filter by permission to fully understand what permissions have been granted.
- **Overridable:** Declare a common Global set of permissions, or vary them entirely by Application or Host.

### 🌐 Cross Origin Resource Sharing (CORS)

- **CORS Support:** Manage the domains that are allows to make CORS requests into your website.
- **Native:** Hooks into the Microsoft's built in .NET CORS middleware to protect your CMS with minimal effort.
- **Optimizely Headers:** Quickly add known Optimizely headers for the Content Delivery and Definition APIs at the click of a button.

### 📋 Response Headers

- **User Friendly Interface:** Manage all of your classic response headers in a nice easy to manage interface.
- **Overridable:** Declare a common Global set of response headers, or vary them entirely by Application or Host.
- **Specialized Security Headers:**
  - `Cross-Origin-Embedder-Policy`
  - `Cross-Origin-Opener-Policy`
  - `Cross-Origin-Resource-Policy`
  - `X-Content-Type-Options`
  - `X-XSS-Protection`
  - `X-Frame-Options`
  - `Referrer-Policy`
  - `Strict-Transport-Security` (HSTS)
- **Custom Headers**
  - Supports adding or removing of any configured header name.

### 📄 Security.txt

- **User Friendly Interface:** Manage your security.txt files in an easy to interface that is familiar to users of Stott Robots Handler.
- **Multi-Application / Host Support:** Write a single security.txt file for your entire CMS, or create them by site or even specific host. 

### ✨ Additional Features

- **Previews:** A preview screen that will show you your complete collection of compiled headers.
- **Headless Support:** APIs can be consumed by your headless solution to serve headers using middleware in well known headless providers.
- **Import/Export:** Export all your settings to back them up before making sweeping changes and import them to roll them back to a known state.
- **Fully Audited:** All changes made within the add-on are audited complete with field value changes.
- **Audit Reporting:** Review all changes made to settings by user, date or record type.
- **Validation:** Client side and server side validation with visual feedback to prevent configuration errors

## Interface

The user interface is split into 8 tabs:

- Content Security Policy
- Cross Origin Resource Sharing
- Permissions Policy
- Response Headers
- Header Preview
- Security.txt File Management
- Audit History
- Tools to Import and Export Settings

![Stott Security Menu](/Images/TabList.png)

Many of these features use a Context Switcher which allows you to view or vary your configuration at a Global, Application or Host level.

![Stott Security Context Switcher](/Images/ContextSwitcher.png)

- An entry for "All Applications" will exist as a Global Configuration.
- An entry will exist for each Application you have configured within your CMS.
- If an Application has more than one visitable Host, then entries will be shown for each available Host Name.

> **TIP:** If you want to specify a different set of security headers for the frontend and the CMS backend of your application, then make sure you configure separate Primary and Edit host names.

### Content Security Policy

The Content Security Policy is split four tabs and has a single Context Selector defined.  The idea of these settings it allows you to define a configuration at either a Global, Application or Host level.

#### Content Security Policy - General Settings

> **Context Switcher:** Allows you to configure global settings, or to override them at an Application or Host level.

This section allows you to enable or disable your content security policy as well as to put it into a reporting only mode.  If Use Report Only Mode is enabled, then any third party source that is not included in your list of CSP Sources will not be blocked, but will show up in your browser console as an error while still executing.  It is recommended that you enable the Report Only mode when you are first configuring and testing your Content Security Policy.

This AddOn has the ability to add both internal and external Content Security Policy reporting endpoints to the CSP definition. In order for functionality like the Violation tab and External Allowlist to function, the "Use Internal Reporting Endpoints" option needs to be turned on. If you want to send your CSP reports to an external provider, then you will need to tick "Use External Reporting Endpoints" and provide values for both "External Report-To Endpoint" and "External Report-Uri Endpoint"

Some digital agencies will be responsible for multiple websites and will have a common set of tools that they use for tracking user interactions.  The Remote Allow List properties allow you to configure a central allow list of sources and directives.  When a violation is detected, this module can check this allow list and add the extra dependencies into the CSP Sources.  You can read more about this further on in this documentation.

![CSP Settings Tab - General Settings](/Images/CspSettingsTab-2A.png)

| Setting | Default | Recommended |
|---------|---------|-------------|
| Enable Content Security Policy (CSP) | false | true |
| Use Report Only Mode | false | false (true during initial configuration) |
| Use Internal Reporting Endpoints | false | true |
| Use External Reporting Endpoints | false | false |
| External Report-To Endpoint | *empty* | *empty* |
| External Report-Uri Endpoint | *empty* | *empty* |
| Use Remote CSP Allow List | false | |
| Remote CSP Allow List Address | *empty* | |
| Upgrade Insecure Requests | false | false |

#### Content Security Policy - Sources

> **Context Switcher:** Allows you to configure global settings, or to **extend** them at an Application and/or Host level.  Sources from matching Global, Application and Host levels will be merged and optimized to prevent duplication.

The CSP Sources tab is the second of four tabs dedicated to managing your Content Security Policy.  This tab has been designed with the premise of understanding what a third party can do and to allow you to grant a third party access to multiple directives all at once and so that you can remove the same third party source just as easily.  Each directive is given a user friendly description to allow less technical people to understand what a third party can do.

![CSP Sources Tab](/Images/CspSourcesTab.png)

Recommendations:

- Only grant **default-src** to either the **'self'** or **'none'** directive.
  - Granting **'self'** the **default-src** directive will say that the current site can perform actions on itself by default.
  - Granting **'none'** the **default-src** directive will say that neither the current site or any third party can perform any action by default.  This will require you to grant specific directives to **'self'**
    - Using **'none'** for a directive will result in any other source at any level (Global, Application, Host or Page) being disregarded for that directive.
- Make sure that you turn on Report Only mode when altering and testing your Content Security Policy.
- Make sure that you turn off Report Only mode when you are confident the right sources have the right directives.
- Make sure that you test all of the following to make sure they do not report errors before turning off report only mode.
  - CMS Editor Interface
  - CMS Admin Interface
  - Third Party Plugin Interface
  - Login / Logout functionality

#### Content Security Policy - Sandbox Settings

> **Context Switcher:** Allows you to configure global settings, or to override them at an Application or Host level.

The CSP Sandbox section is dedicated to the **sandbox** directive.  Unlike other directives such as **script-src**, the **sandbox** directive does not operate grant permissions to sources, but instead instruct the browser on what APIs and browser functionality the website can access.

![CSP Settings Tab - Sandbox Settings Section](/Images/CspSettingsTab-2B.png)

#### Content Security Policy - Violations

> **Context Switcher:** Shows you violations that relate to your selected Application and Host.  When you use the "Create CSP Entry" CTA here, it will respect your currently chosen context.

The CSP Violations tab is the forth tab dedicated to managing your Content Security Policy.  This tab requires a developer to add the reporting view component to the website (read more below under CSP Reporting).  When the plugin receives a report of a violation of the Content Security Policy, it will make a record of the third party source and what directive was violated. This is then presented to the user so that that can see how often a violation is happening and when it last happened.  A handy **Create CSP Entry** button allows the user to quickly merge the violated source and directive into the Content Security Policy.

![CSP Violations Tab](/Images/CspViolationTab.png)

### Cross Origin Resource Sharing

> **Please Note:** CORS settings are applied at a server level, the Context Switcher is absent by design.

The CORS section is new in version 2.0.0 and allows the user to configure the Cross-Origin Resource Sharing headers for the website.  This is used to grant permissions to third party websites to consume APIs and content from your website.  As trends have moved towards headless and hybrid solutions, controlling your CORS headers can be essential to allowing hybrid solutions to work.

![CORS Tab](/Images/CorsTab.png)

| Setting | Default | Recommended |
|---------|---------|-------------|
| Enable Cross-Origin Resource Sharing (CORS) | false | false |
| Allowed Origins | *empty* | *populated when enabling CORS* |
| Allowed HTTP Methods | *empty* | *populated when enabling CORS* |
| Allowed Headers | *empty* | *populated when enabling CORS* |
| Expose Headers | *empty* | *populated when enabling CORS* |
| Allow Credentials | false |  |
| Maximum Age | 1 second | 2 hours (1 second when testing third party access) |

A new button has been added called "Add Content Delivery/Definition API Headers".  When clicked, the following headers will be added to the list of Expose Headers:

- x-epi-contentguid
- x-epi-branch
- x-epi-siteid
- x-epi-startpageguid
- x-epi-remainingroute
- x-epi-contextmode
- x-epi-continuation

### Permission Policy

> **Context Switcher:** Allows you to configure global settings, or to override them at an Application or Host level. When you choose to override at an application or host level, settings from the nearest lower level will be replicated.

The Permission Policy section introduces support for the `Permission-Policy` header.  The header can be activated or deactivated as a whole and each directive can can be configured individually to:

- Disabled: Omitted from the Permission Policy
- Allow None: Outputs as `directive-name:()`
- Allow All Websites: Outputs as `directive-name:*`
- Allow Just This Website: Outputs as `directive-name:(self)`
- Allow this website and specific third party websites: Outputs like `directive-name:(self "https://www.example.com)`
- Allow specific third party websites: Outputs as `directive-name:("https://www.example.com)`

![Security Headers Tab](/Images/PermissionPolicy.png)

### Response Headers

> **Context Switcher:** Allows you to configure global settings, or to override them at an Application or Host level. When you choose to override at an application or host level, settings from the nearest lower level will be replicated.

The Response Headers tab allows you to manage adding and removing of simple response headers. As well as having recommended OWASP headers, users can define custom headers to be added or removed from page requests.

For traditional / in-process websites, the order of your middlewares will impact the success rate for removal of headers. Also headers added after the response has been served will not be affected, this means headers added by CloudFlare for example will not be removed.

For Headless users, the responsibility to add and remove the headers will take place in the head.

![Response Headers Tab](/Images/ResponseHeaders.png)

### Preview

> **Context Switcher:** Allows you preview what your headers will be at a Global, Application or Host level.

The preview screen will show you the compiled headers that will be returned as part of any GET request.  This does not include CORS headers as these vary based on request or may only be exposed as part of a pre-flight request by the browser.

![CORS Tab](/Images/PreviewTab.png)

### Security.txt Files

A security.txt file provides a standardized way for security researchers to report vulnerabilities to an organization by clearly stating contact details and disclosure policies. It helps ensure security issues are reported responsibly and reach the right people quickly. This screen allows you to manage security.txt files on a global, per site or even per host basis and serves the content on a path of `/.well-known/security.txt`.  You can read more about security.txt files on the official [security.txt specification page](https://securitytxt.org/).

**New in version 4.0.0**

![Interface for Managing security.txt files](/Images/SecurityTxtFiles.png)

### Audit

Any change to any of the security headers requires an Authorised user. Every API that writes data for this module will reject any change that does not contain an authorised user.  This is true even if a developer was to grant the *Everyone* role access to the security module in the website startup code (don't do this!).  Every change that is made is attributed to that user along with a detailed breakdown of every single property changed.

Please note that this module does not contain any code that clears down the audit table.

![CORS Tab](/Images/AuditTab.png)

### Tools

The tools tab introduces the ability to import and export your entire configuration.  The Export function will allow you to select a single Global, Application or Host Name context to export as a JSON file.  The Import function will require the same JSON file structure and will allow you to choose any Global, Application or Host Name level to import the settings back in.

There was a lot of consideration around whether export and import should include all contexts.  A decision was made to export and import at a specific level.  This allows you to copy settings from one Application to another irrespective of whether it is in the same environment or not.

The Delete CSP Violation Reports function allows you to manually clear down CSP violation reports on or before a chosen date.  This is useful when a blocked URL has captured an undesirable value, such as a name or email address, and you do not want to wait for the scheduled job to remove reports older than 30 days.  Clicking "Delete Reports" opens a modal where you choose the date; confirming the delete permanently removes every report, across all Applications and Host Names, that was last reported on or before that date.

![Tools Tab](/Images/ToolsTab.png)

## Configuration

After pulling in a reference to the Stott.Security.Optimizely project, you only need to ensure the following lines are added to the startup class of your solution:

```C#
public void ConfigureServices(IServiceCollection services)
{
    services.AddStottSecurity();
}

public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseStottSecurity();

    app.UseEndpoints(endpoints =>
    {
        endpoints.MapContent();
        endpoints.MapControllers();
    });
}
```

The call to ```services.AddStottSecurity()``` in the ```ConfigureServices(IServiceCollection services)``` sets up the dependency injection requirements for the security module and is required to ensure the solution works as intended.  This works by following the Services Extensions pattern defined by microsoft.

The call to ```app.UseStottSecurity()``` in the ```Configure(IApplicationBuilder app, IWebHostEnvironment env)``` method sets up the CSP middleware.  This should be declared immediately before the ```app.UseEndpoints(...)``` method to ensure that the headers are added to content pages.

This solution also includes an implementation of ```IMenuProvider``` which ensures that the CSP administration pages are included in the CMS Admin menu under the title of "CSP".  You do not have to do anything to make this work as Optimizely CMS will scan and action all implementations of ```IMenuProvider```.

### NONCE Specific Support

> 💡 Please note that the Optimizely CMS Editor and Admin interfaces are not compatible with nonce in the Content Security Policy.  This is automatically handled for you.  Read more in the Nonce and Hash Exclusions section below.

In order to add NONCE to your Content Security Policy:

- Go to the CSP sources screen
- Click on the "Add Source" button
- Click on the "Source" box and a list of options will appear, select `'nonce-random'` from the list of options (Alternatively type it in).
- Select one or more of the following directives for the nonce:
  - `script-src`
  - `script-src-elem`
  - `style-src`
  - `style-src-elem`

You can follow these same steps to add `'strict-dynamic'`.  If you are a v3.2 or less existing user, the migration from CSP Settings to CSP Sources will be automatically performed when upgrading to v4.

A tag helper has been created which targets `<script>` and `<style>` tags which have a `nonce` attribute.  This will ensure that the generated nonce for the current request will be updated to have the correct `nonce` value that matches the `content-security-policy` header.  In order for this to work, you will need to do the following:

Add the following line to `_ViewImports.cshtml`:
```
@addTagHelper *, Stott.Security.Optimizely
```

Decorate your `<script>` tags with either an empty or unassigned `nonce` attribute:
```
<script nonce src="https://www.example.com/script-one.min.js"></script>
<script nonce="" src="https://www.example.com/script-two.min.js"></script>
```

Decorate your `<style>` tags with either an empty or unassigned `nonce` attribute:
```
<style nonce>...</style>
<style nonce="">...</style>
```

The `services.AddStottSecurity()` method in your `startup.cs` will automatically instruct Optimizely CMS to generate `nonce` attributes on all script tags generated by the CMS.

### Hash Specific Support

> 💡 Please note that the Optimizely CMS Editor and Admin interfaces are not compatible with hashes in the Content Security Policy.  This is automatically handled for you.  Read more in the Nonce and Hash Exclusions section below.

If you have inline JavaScript and Styles either as elements or as attributes, you can add hashes for these to your content security policy.  A hash should be generated based on all characters within the specific script element, style element, JavaScript attribute or style attribute. When at least one hash or `'unsafe-hashes'` exists for a directive, then only JavaScript and Styles that match a hash will be executed. Currently support exists for sha-256, sha-384 and sha-512.

Please note that hash support is there for legacy applications.  Ideally your application should have JavaScript and Styles in compiled JS and CSS files and use nonce attributes to allow them to be executed.  Any tags injected by GTM should ideally follow the GTM pattern for applying nonce attributes.

### Nonce and Hash Exclusions

The CMS Editor and Administrator interfaces are not compatible with nonce or hashes.  To ensure that your CSP does not lock you out of your own site, this addon can be configured with a set of nonce and hash exclusion paths.  If a request is made on one of these paths then the following are stripped out of the Content Security Policy:

- `'nonce-random'`
- `'unsafe-hashes'`
- Any hash value like `'sha256-calculated'`, `'sha384-calculated'` and `'sha512-calculated'`

By default, any request starting with the following url segments will be clashed as an exclusion path:

- `/episerver`
- `/ui`
- `/util`
- `/stott.robotshandler`
- `/stott.security.optimizely`

You can configure additional exclusion paths in your startup.cs by either replacing `NonceHashExclusionPaths` or adding additional paths like so:

```C#
services.AddStottSecurity(cspSetupOptions =>
{
    cspSetupOptions.ConnectionStringName = "EPiServerDB";
    cspSetupOptions.NonceHashExclusionPaths.Add("/exclude-me");
},
authorizationOptions => { ... });
```

Additionally, the Optimizely Quick Navigator that shows on the client side for CMS users is not compatible with hashes, but is compatible with nonce attributes.  This is because the quick navigator is rendered with a nonce, but the value within the script tag varies by page.  If you are using hashes, then the quick navigator will simply not render.

## Additional Configuration Customisation

The configuration of the module has some scope for modification by providing configuration in the service extension methods.  Both the provision of ```cspSetupOptions``` and ```authorizationOptions``` are optional in the following example.

Example:
```C#
services.AddStottSecurity(cspSetupOptions =>
{
    cspSetupOptions.ConnectionStringName = "EPiServerDB";
},
authorizationOptions => 
{
    authorizationOptions.AddPolicy(CspConstants.AuthorizationPolicy, policy =>
    {
        policy.RequireRole("WebAdmins");
    });
});
```

### Authentication With Optimizely Opti ID

If you are using the new Optimizely Opti ID package for authentication into Optimizely CMS and the rest of the Optimizely One suite, then you will need to define the `authorizationOptions` for this module as part of your application start up.  This should be a simple case of adding `policy.AddAuthenticationSchemes(OptimizelyIdentityDefaults.SchemeName);` to the `authorizationOptions` as per the example below.

```C#
serviceCollection.AddStottSecurity(cspSetupOptions =>
{
    cspSetupOptions.ConnectionStringName = "EPiServerDB";
},
authorizationOptions =>
{
    authorizationOptions.AddPolicy(CspConstants.AuthorizationPolicy, policy =>
    {
        policy.AddAuthenticationSchemes(OptimizelyIdentityDefaults.SchemeName);
        policy.RequireRole("WebAdmins");
    });
});
```

### Default Configuration Options

| Configuration | Default Values | Notes |
|---------------|----------------|-------|
| Allowed Roles | **WebAdmins** or **CmsAdmins** or **Administrator** | Defines the roles required in order to access the Admin interface. |
| Connection String Name | **EPiServerDB** | Defines which connection string to use for modules data storage.  Must be a SQL Server connection string. |

## CSP Reporting

The CSP will always be generated with both the `report-to` and `report-uri` directives.  This is because browser support for `report-to` is still growing while support for `report-uri` is wide spread.  Browsers which support `report-to` will also ignore `report-uri`.

Please note that reports sent to the `report-uri` are sent on an individual error basis.  With the introduction of `report-to`, browsers are meant to send errors in batches in a report.  However it is noted that browsers such as MacOs Safari are sending reports in the style of `report-uri` to the `report-to` endpoints.

It is recommended that you only allow Internal Reporting to be turned on while you are actively monitoring the website for errors as the reports increase traffic to the webserver.

## Agency Allow Listing

SEO and Data teams within Digital Agencies, may have many sites which they have to maintain collectively as a team.  Approving a new tool to be injected via GTM may be made once, but may need applying to dozens of websites, each of which may have it's own CSP allow list.

When the plugin receives a report of a CSP violation, then this plugin can automatically extend the allow list for the site based on centralized approved list.

Please note a consultation is in progress which affects long term support for this feature.  Share your voice here: [Consultation : Do you use the Remote CSP Allow List?](https://github.com/GeekInTheNorth/Stott.Security.Optimizely/discussions/258)

### Central Allow List Structure

The structure of the central allow list must exist as a JSON object reachable by a GET method for the specified Allow List Url.  The JSON returned should be an array with each entry having a ```sourceUrl``` and an array of ```directives```. All of these should be valid strings.

```JSON
[
	{
		"sourceUrl": "https://*.google.com",
		"directives": [ "default-src" ]
	},
	{
		"sourceUrl": "https://*.twitter.com",
		"directives": [ "script-src", "style-src" ]
	},
	{
		"sourceUrl": "https://pbs.twimg.com",
		"directives": [ "img-src" ]
	}
]
```

## Default CSP Settings

In order to prevent a CSP from preventing Optimizely CMS from functioning optimally, the following sources and directives are automatically generated on application start provided that no CSP Sources currently exist:

| Source | Default Directives |
|--------|--------------------|
| 'self' | default-src, child-src, connect-src, font-src, frame-src, img-src, script-src, script-src-elem, style-src, style-src-elem |
| 'unsafe-inline' | script-src, script-src-elem, style-src, style-src-elem |
| 'unsafe-eval' | script-src, script-src-elem |
| data: | img-src |
| https://*.cloudfront.net/graphik/ | font-src |
| https://*.cloudfront.net/lato/ | font-src |

## Extending the CSP for a single content page

If you have the need to extend the Content Security Policy for individual pages, then you can decorate the page content type with the `IContentSecurityPolicyPage` interface and implement the `ContentSecurityPolicySources` as per the following example:

```
public class MyPage : PageData, IContentSecurityPolicyPage
{
    [Display(
        Name = "Content Security Policy Sources",
        Description = "The following Content Security Policy Sources will be merged into the global Content Security Policy when visiting this page",
        GroupName = "Security",
        Order = 10)]
    [EditorDescriptor(EditorDescriptorType = typeof(CspSourceMappingEditorDescriptor))]
    public virtual IList<PageCspSourceMapping> ContentSecurityPolicySources { get; set; }
}
```

When a user visits this page, the sources added to this control will be merged into the main content security policy. As caching is used to improve the performance of the security header resolution, if a page implements `IContentSecurityPolicyPage` then the cache key used will include both the Content Id and ticks from the modified date of the page.  If the page being visited does not implement this interface, then the cache key used will be the globally unique value.

This module hooks into the Optimizely PublishingContent events as exposed by `IContentEvents`.  When a publish event is raised for a page that inherits `IContentSecurityPolicyPage`, then ALL CSP related cache is removed based on a master key.  If for some reason, the publishing events are not clearing the cache for any given page, then forcing an update of the Modified Date for the page will result in a new cache key being required for that page.

## Cross-Origin Resource Sharing

Support for managing the CORS headers has been introduced within version 2.0.0.0.

### Configuration

The Service Extensions for setting up the CORS functionality now call the default microsoft service extensions for setting up CORS.  If your solution is already configured to use CORS then remove the following from the startup.cs:

```
// REMOVE THIS
services.AddCors();

// REMOVE THIS
builder.UseCors(...);
```

The standard configuration will set up a CORS Policy of `Stott:SecurityOptimizely:CORS` which is defined as a static variable as `CspConstants.CorsPolicy` that will be used for the entire website.  Microsoft's default implementation of `ICorsPolicyProvider` is replaced with a custom implementation within this package called `CustomCorsPolicyProvider` that will always load the policy as defined in the administration interface.

### Support For Additional CORS Policies

If you want to make an exception to the CORS Policy of `Stott:SecurityOptimizely:CORS` for a specific route.  Then you can define an additional hard coded CORS Policy using the `services.AddCors(...)` method as follows:

```C#
services.AddCors(x =>
{
    x.AddPolicy("TEST-POLICY", x =>
    {
        x.AllowAnyMethod();
        x.AllowAnyOrigin();
        x.AllowAnyHeader();
    });
});
```

On a Controller Action that then uses the `[EnableCors("TEST-POLICY")]`, if the policy has been defined in code, then it will be used.  In all other cases the CORS policy defined by this module will be used instead.  The priority of which policy is used is in the following order:

- If the provided policy name is null or empty or whitespace, then the module policy will be used.
- If the provided policy name matches the module policy name, then the module policy will be used.
- If a code based policy is found that matches the provided policy name, then the code based policy will be used.
- If a code based policy cannot be found that matches the requested policy name, then the module policy will be used.

## Headless Support

This module was originally built to support a traditional headed CMS solution.  In order to support hybrid and headless solutions, the header configuration can be retrieved from the CMS using an API request.  The following end points do not require authorisation by design and include absolute urls for reporting violations.  You can read more about using Stott Security for Headless solutions in this article by Minesh Shah [Dynamic CSP Management for Headless and Hybrid Optimizely CMS with Next.js](https://world.optimizely.com/blogs/Minesh-Shah/Dates/2025/9/dynamic-content-security-policy-management-with-optimizely-cms-in-headless-architecture/).

Both of the following APIs accept an optional query string of `pageId` which can be used to render the headers in the context of a specific content page.  This allows the headless solution to support the extension of CSP Sources for pages implementing `IContentSecurityPolicyPage`.

If your solution is headless with multiple applications or hosts, you can also specify the `appId` or `hostName` you want to retrieve your headers for.

### Header Listing API:

*Please note that when a header has `"isRemoval": false`, then it should be removed from a response.*

Url Examples:
- /stott.security.optimizely/api/compiled-headers/list/
- /stott.security.optimizely/api/compiled-headers/list/?pageId=123
- /stott.security.optimizely/api/compiled-headers/list/?appId=cms13&hostName=example.com
- /stott.security.optimizely/api/compiled-headers/list/?appId=cms13&hostName=example.com&pageId=123

Example Response:
```
[
    {
        "key": "a-custom-header",
        "value": "a-value",
        "isRemoval": false
    },
    {
        "key": "Content-Security-Policy",
        "value": "default-src \u0027self\u0027;...", // Full CSP will be included
        "isRemoval": false
    },
    {
        "key": "server",
        "value": "",
        "isRemoval": true
    },
    {
        "key": "X-Content-Type-Options",
        "value": "nosniff",
        "isRemoval": false
    },
    {
        "key": "X-Xss-Protection",
        "value": "0",
        "isRemoval": false
    }
]
```

### Header Content API

Url Examples:
- /stott.security.optimizely/api/compiled-headers/{headerName}
- /stott.security.optimizely/api/compiled-headers/X-Frame-Options
- /stott.security.optimizely/api/compiled-headers/{headerName}?appId=cms13&hostName=example.com
- /stott.security.optimizely/api/compiled-headers/{headerName}?appId=cms13&hostName=example.com&pageId=123

Example Response:
```
SAMEORIGIN
```

## FAQ

### My static files like server-error.html do not have the CSP applied

Make sure that the call to `app.UseStaticFiles()` is made after the call to `app.UseStottSecurity()` to ensure that the CSP middleware is applied to the static file request.

### My Page which implements `IContentSecurityPolicyPage` is not updating with the global content security policy changes.

Pages that use `IContentSecurityPolicyPage` use a separate CSP cache entry to the global CSP cache.  The cache will expire after 1 hour, or you can force a cache clearance for that page by updating the modified date of the page.

### What mode is the best mode to test my CSP with?

It is highly recommended that you put your global CSP into Report Only mode while you test changes to the Content Security Policy.  As this is applied globally (including to the CMS back end) there is a potential for you to damage your CMS editor experience if your Content Security Policy disallows essential CMS functions.

### What if I lock myself out of the website with a bad CSP?

Browser extensions exist which allow a browser to ignore the Content Security Policy.  Edge for example has an extension called [Disable Content-Security-Policy](https://microsoftedge.microsoft.com/addons/detail/disable-contentsecurity/ecmfamimnofkleckfamjbphegacljmbp). Enabling this extension will allow you to get back into your website and correct the content security policy.

### How Can I Tell What Version I Have Installed

The version number now appears as part of the browser tab title when the user is viewing the Stott Security interface, e.g. "Stott Security | 3.0.0.0".  Alternaltively navigate to the Plugin Manager within the CMS Admin interface.

## Contributing

I am open to contributions to the code base.  The following rules should be followed:

1. Contributions should be made by Pull Requests.
2. All commits should have a meaningful messages.
3. All commits should have a reference to your GitHub user.
4. Ideally all new changes should include appropriate unit test coverage.

### Technologies Used

CMS 13

- CMS 12:
  - .NET 6.0, 8.0, 9.0, 10.0
  - Optimizely CMS (EPiServer.CMS.UI.Core 12.x.x)
  - Entity Framework (Microsoft.EntityFrameworkCore.SqlServer 6.x.x / 8.x.x / 9.x.x / 10.x.x)
- CMS 13:
  - .NET 10.0
  - Optimizely CMS (EPiServer.CMS.UI.Core 13.x.x)
  - Entity Framework (Microsoft.EntityFrameworkCore.SqlServer 10.x.x)
- MVC
- Razor Class Libraries
- React
- Bootstrap for React
- NUnit & Moq

