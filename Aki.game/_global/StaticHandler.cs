using System;
using Aki.Protocol;
using Google.Protobuf;

public class StaticHandler : IHandler
{
	public Func<Entity?, IMessage, CombatCommon?, bool>? Preprocessor;

	public Action<Entity?, IMessage, CombatCommon?>? Listener;

	public EHandlerType Type => EHandlerType.Static;

	public bool? IsSync { get; set; }

	public bool? IsCache { get; set; }
}
