using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading;
using Soenneker.Dtos.AdaptiveCard.Attachments;

namespace Soenneker.Dtos.MsTeams.Card;

/// <summary>
/// Represents a Microsoft Teams message containing one or more Adaptive Card attachments.
/// </summary>
public class MsTeamsCard
{
    // Preserve explicit null assignments while deferring the default list until first use.
    private static readonly List<AdaptiveCardAttachments> _uninitialized = [];

    /// <summary>
    /// Teams message type, such as <c>message</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "message";

    /// <summary>
    /// Adaptive Card attachments included in the Teams message.
    /// </summary>
    [JsonPropertyName("attachments")]
    public List<AdaptiveCardAttachments> Attachments
    {
        get
        {
            List<AdaptiveCardAttachments> current = field;
            if (!ReferenceEquals(current, _uninitialized))
                return current;

            List<AdaptiveCardAttachments> created = [];
            current = Interlocked.CompareExchange(ref field, created, _uninitialized);
            return ReferenceEquals(current, _uninitialized) ? created : current;
        }
        set;
    } = _uninitialized;
}
