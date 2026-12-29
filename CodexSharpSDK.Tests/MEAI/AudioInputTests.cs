using ManagedCode.CodexSharpSDK.Execution;
using ManagedCode.CodexSharpSDK.Extensions.AI.Internal;
using ManagedCode.CodexSharpSDK.Models;
using Microsoft.Extensions.AI;

namespace ManagedCode.CodexSharpSDK.Extensions.AI.Tests;

public sealed class AudioInputTests
{
    [Test]
    public async Task NativeAudioMappedWithoutWritingAPromptOrAFile()
    {
        var data = new byte[] { 1, 2, 3 };
        var user = new ChatMessage(ChatRole.User, [new TextContent("listen"), new DataContent(data, "audio/wav")]);
        var (prompt, attachments) = ChatMessageMapper.ToCodexInput([user]);
        var inputs = ChatMessageMapper.BuildUserInput(prompt, attachments);
        var audio = inputs.OfType<AudioInput>().Single();
        data[0] = 4;
        var turn = AppServerOptions.Turn(new CodexExecArgs { Input = prompt, Audio = [audio] }, new(), new(), "thread");
        var parts = turn["input"]!.AsArray();
        await Assert.That(parts.Count).IsEqualTo(2);
        await Assert.That(parts[0]!["text"]!.GetValue<string>()).IsEqualTo("listen");
        await Assert.That(parts[1]!["type"]!.GetValue<string>()).IsEqualTo("audio");
        await Assert.That(parts[1]!["url"]!.GetValue<string>()).IsEqualTo("data:audio/wav;base64,AQID");
        await Assert.That(audio.ToString().Contains("AQID", StringComparison.Ordinal)).IsFalse();
    }

    [Test]
    public async Task NativeAudioRejectsEmptyOrInvalidAttachments()
    {
        await Assert.That(() => new AudioInput(ReadOnlyMemory<byte>.Empty, "audio/wav")).ThrowsException();
        await Assert.That(() => new AudioInput(new byte[] { 1 }, "image/png")).ThrowsException();
        await Assert.That(() => new AudioInput(new byte[] { 1 }, "audio/wav,evil")).ThrowsException();
    }
}
