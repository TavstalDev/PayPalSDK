using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Tavstal.PayPalSDK.Models.Common;
using Tavstal.PayPalSDK.Models.Common.Addressing;
using Tavstal.PayPalSDK.Models.Common.Payments;
using Tavstal.PayPalSDK.Models.Common.Plans;
using M31.FluentApi.Attributes;

namespace Tavstal.PayPalSDK.Models.Subscriptions.Bodies;

/// <summary>
/// Represents the body of a request to revise a subscription.
/// </summary>
[FluentApi(builderClassName: "{Name}Builder")]
public class SubscriptionReviseRequestBody
{
    /// <summary>
    /// Gets or sets the unique identifier of the subscription plan.
    /// </summary>
    /// <remarks>
    /// The plan ID must not exceed 26 characters.
    /// </remarks>
    [FluentMember(0)]
    [FluentSkippable]
    [JsonPropertyName("plan_id")]
    [StringLength(26)]
    public string? PlanId { get; set; }

    /// <summary>
    /// Gets or sets the quantity associated with the subscription.
    /// </summary>
    /// <remarks>
    /// The quantity must not exceed 36 characters.
    /// </remarks>
    [FluentMember(1)]
    [FluentSkippable]
    [JsonPropertyName("quantity")]
    [StringLength(36)]
    public string? Quantity { get; set; }

    /// <summary>
    /// Gets or sets the shipping amount for the subscription.
    /// </summary>
    /// <remarks>
    /// The shipping amount is represented as a <see cref="Money"/> object.
    /// </remarks>
    [FluentMember(2)]
    [FluentSkippable]
    [JsonPropertyName("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    /// <summary>
    /// Gets or sets the shipping address for the subscription.
    /// </summary>
    /// <remarks>
    /// The shipping address is represented as a <see cref="Shipping"/> object.
    /// </remarks>
    [FluentMember(3)]
    [FluentSkippable]
    [JsonPropertyName("shipping_address")]
    public Shipping? ShippingAddress { get; set; }

    /// <summary>
    /// Gets or sets the application context for the subscription.
    /// </summary>
    /// <remarks>
    /// The application context provides additional configuration for the subscription.
    /// </remarks>
    [FluentMember(4)]
    [FluentSkippable]
    [JsonPropertyName("application_context")]
    public ApplicationContext? ApplicationContext { get; set; }

    /// <summary>
    /// Gets or sets the details of the subscription plan.
    /// </summary>
    /// <remarks>
    /// The plan is represented as a <see cref="SubscriberPlan"/> object.
    /// </remarks>
    [FluentMember(5)]
    [FluentSkippable]
    [JsonPropertyName("plan")]
    public SubscriberPlan? Plan { get; set; }

    /// <summary>
    /// Fluent build method implementation
    /// </summary>
    [FluentMethod(6, "Build")]
    public void Build()
    {
    }
}