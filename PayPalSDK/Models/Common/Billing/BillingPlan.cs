using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Tavstal.PayPalSDK.Models.Common.Payments;
using M31.FluentApi.Attributes;

namespace Tavstal.PayPalSDK.Models.Common.Billing;

/// <summary>
/// Represents a billing plan in the PayPal SDK.
/// </summary>
[FluentApi(builderClassName: "{Name}Builder")]
public class BillingPlan
{
    /// <summary>
    /// Gets or sets the billing cycles associated with the billing plan.
    /// </summary>
    /// <remarks>
    /// This field is required and contains a list of billing cycles.
    /// </remarks>
    [FluentMember(0)]
    [JsonPropertyName("billing_cycles")]
    [Required]
    public List<BillingCycle>? BillingCycles { get; set; }

    /// <summary>
    /// Gets or sets the name of the billing plan.
    /// </summary>
    /// <remarks>
    /// This field is optional and has a maximum length of 127 characters.
    /// </remarks>
    [FluentMember(1)]
    [FluentSkippable]
    [JsonPropertyName("name")]
    [StringLength(127)]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the setup fee for the billing plan.
    /// </summary>
    /// <remarks>
    /// This field is optional and represents the monetary value of the setup fee.
    /// </remarks>
    [FluentMember(2)]
    [FluentSkippable]
    [JsonPropertyName("setup_fee")]
    public Money? SetupFee { get; set; }

    /// <summary>
    /// Fluent build method implementation
    /// </summary>
    [FluentMethod(3, "Build")]
    public void Build()
    {
    }
}