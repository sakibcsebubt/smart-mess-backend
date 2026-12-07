using Microsoft.AspNetCore.Authorization;

namespace SmartMess.WebAPI.Filters;

/// <summary>Lets members use an endpoint. Everything without it is owner only.</summary>
public sealed class MembersAllowedAttribute() : AuthorizeAttribute(AuthPolicies.SignedIn);
