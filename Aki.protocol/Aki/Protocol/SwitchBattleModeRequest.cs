using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchBattleModeRequest)]
public sealed class SwitchBattleModeRequest : IMessage<SwitchBattleModeRequest>, IMessage, IEquatable<SwitchBattleModeRequest>, IDeepCloneable<SwitchBattleModeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ClientFieldNumber = 5;

	private bool client_;

	public const int ClientControllerModuleFieldNumber = 15;

	private BattleModule clientControllerModule_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Client
	{
		get
		{
			return client_;
		}
		set
		{
			client_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleModule ClientControllerModule
	{
		get
		{
			return clientControllerModule_;
		}
		set
		{
			clientControllerModule_ = value;
		}
	}

	public static SwitchBattleModeRequest Create()
	{
		return new SwitchBattleModeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchBattleModeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchBattleModeRequest(SwitchBattleModeRequest other)
		: this()
	{
		client_ = other.client_;
		clientControllerModule_ = other.clientControllerModule_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchBattleModeRequest Clone()
	{
		return new SwitchBattleModeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchBattleModeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchBattleModeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Client != other.Client)
		{
			return false;
		}
		if (ClientControllerModule != other.ClientControllerModule)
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
		if (Client)
		{
			num ^= Client.GetHashCode();
		}
		if (ClientControllerModule != BattleModule.Damage)
		{
			num ^= ClientControllerModule.GetHashCode();
		}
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
		if (Client)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(Client);
		}
		if (ClientControllerModule != BattleModule.Damage)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ClientControllerModule);
		}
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
		if (Client)
		{
			num += 2;
		}
		if (ClientControllerModule != BattleModule.Damage)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ClientControllerModule);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SwitchBattleModeRequest other)
	{
		if (other != null)
		{
			if (other.Client)
			{
				Client = other.Client;
			}
			if (other.ClientControllerModule != BattleModule.Damage)
			{
				ClientControllerModule = other.ClientControllerModule;
			}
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
			case 40u:
				Client = input.ReadBool();
				break;
			case 120u:
				ClientControllerModule = (BattleModule)input.ReadEnum();
				break;
			}
		}
	}
}
