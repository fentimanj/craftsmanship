namespace Lesson10.tests;

using FluentAssertions;
using src;
using src.Enums;
using src.Models;

public class CommandProcessorShould
{
    [Fact]
    public void InvokeOneInstructionOnTheRover_WhenProcessCommandInvokved_GivenOneInstructionFromTheSender()
    {
        var nasaInstructionInput = "L";


        var spyReceiver = new SpyInstructionReceiver();
        IInstructionTransmitter instructionTransmitter = null;
        var commandProcessor = new CommandProcesser(instructionTransmitter, spyReceiver);
        
        commandProcessor.SendCommand(nasaInstructionInput);
        
        spyReceiver.CommandsReceived.Should().BeEquivalentTo([CommandType.TurnLeft]);
    }
}

public class SpyInstructionReceiver : IInstructionProcessor
{
    public readonly List<CommandType> CommandsReceived = [];

    public void TakeInstructions(CommandType[] moves)
    {
        this.CommandsReceived.AddRange(moves);
    }
}

public class CommandProcesser
{
    private readonly IInstructionTransmitter instructionTransmitter;
    private readonly IInstructionProcessor instructionProcessor;

    public CommandProcesser(IInstructionTransmitter instructionTransmitter, IInstructionProcessor instructionProcessor)
    {
        this.instructionTransmitter = instructionTransmitter;
        this.instructionProcessor = instructionProcessor;
    }

    public void SendCommand(string commandsAsString)
    {
        var commands = commandsAsString.ParseCommands();
        this.instructionProcessor.TakeInstructions(commands);
    }
}

public interface IInstructionTransmitter
{
}