namespace ManagedCode.CodexSharpSDK.Models;

/// <summary>Inline audio for a native Codex app-server turn. Requires an audio-capable model.</summary>
public sealed record AudioInput : UserInput
{
    internal string DataUrl { get; }

    /// <summary>Snapshots the supplied audio. The SDK never creates an audio file or transcribes locally.</summary>
    public AudioInput(ReadOnlyMemory<byte> data, string mediaType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaType);
        if (!mediaType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase) || mediaType.Length == 6 ||
            mediaType.AsSpan(6).ContainsAnyExcept("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._+".AsSpan()))
        {
            throw new ArgumentException("Expected an audio media type without parameters.", nameof(mediaType));
        }
        if (data.IsEmpty)
        {
            throw new ArgumentException("Audio cannot be empty.", nameof(data));
        }
        DataUrl = $"data:{mediaType.ToLowerInvariant()};base64,{Convert.ToBase64String(data.Span)}";
    }
}
