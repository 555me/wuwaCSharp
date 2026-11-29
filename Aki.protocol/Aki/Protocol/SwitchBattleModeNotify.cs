using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchBattleModeNotify)]
public sealed class SwitchBattleModeNotify : IMessage<SwitchBattleModeNotify>, IMessage, IEquatable<SwitchBattleModeNotify>, IDeepCloneable<SwitchBattleModeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ServerControllerModulesFieldNumber = 6;

	private static readonly FieldCodec<BattleModule> _repeated_serverControllerModules_codec = FieldCodec.ForEnum<BattleModule>(50u, (Func<BattleModule, int>)((BattleModule x) => (int)x), (Func<int, BattleModule>)((int x) => (BattleModule)x));

	private readonly RepeatedField<BattleModule> serverControllerModules_ = new RepeatedField<BattleModule>();

	public const int ClientControllerModulesFieldNumber = 14;

	private static readonly FieldCodec<BattleModule> _repeated_clientControllerModules_codec = FieldCodec.ForEnum<BattleModule>(114u, (Func<BattleModule, int>)((BattleModule x) => (int)x), (Func<int, BattleModule>)((int x) => (BattleModule)x));

	private readonly RepeatedField<BattleModule> clientControllerModules_ = new RepeatedField<BattleModule>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BattleModule> ServerControllerModules => serverControllerModules_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BattleModule> ClientControllerModules => clientControllerModules_;

	public static SwitchBattleModeNotify Create()
	{
		return new SwitchBattleModeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchBattleModeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchBattleModeNotify(SwitchBattleModeNotify other)
		: this()
	{
		serverControllerModules_ = other.serverControllerModules_.Clone();
		clientControllerModules_ = other.clientControllerModules_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchBattleModeNotify Clone()
	{
		return new SwitchBattleModeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchBattleModeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchBattleModeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!serverControllerModules_.Equals(other.serverControllerModules_))
		{
			return false;
		}
		if (!clientControllerModules_.Equals(other.clientControllerModules_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ((object)serverControllerModules_).GetHashCode();
		num ^= ((object)clientControllerModules_).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		serverControllerModules_.WriteTo(ref output, _repeated_serverControllerModules_codec);
		clientControllerModules_.WriteTo(ref output, _repeated_clientControllerModules_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += serverControllerModules_.CalculateSize(_repeated_serverControllerModules_codec);
		num += clientControllerModules_.CalculateSize(_repeated_clientControllerModules_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SwitchBattleModeNotify other)
	{
		if (other != null)
		{
			serverControllerModules_.Add((IEnumerable<BattleModule>)other.serverControllerModules_);
			clientControllerModules_.Add((IEnumerable<BattleModule>)other.clientControllerModules_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 48u:
			case 50u:
				serverControllerModules_.AddEntriesFrom(ref input, _repeated_serverControllerModules_codec);
				break;
			case 112u:
			case 114u:
				clientControllerModules_.AddEntriesFrom(ref input, _repeated_clientControllerModules_codec);
				break;
			}
		}
	}
}
