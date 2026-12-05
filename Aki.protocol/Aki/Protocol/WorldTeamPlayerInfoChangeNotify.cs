using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WorldTeamPlayerInfoChangeNotify)]
public sealed class WorldTeamPlayerInfoChangeNotify : IMessage<WorldTeamPlayerInfoChangeNotify>, IMessage, IEquatable<WorldTeamPlayerInfoChangeNotify>, IDeepCloneable<WorldTeamPlayerInfoChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 12;

	private int playerId_;

	public const int ChangeTypeFieldNumber = 10;

	private WorldTeamPlayerChangeType changeType_;

	public const int IntValueFieldNumber = 2;

	private int intValue_;

	public const int StringValueFieldNumber = 14;

	private string stringValue_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerChangeType ChangeType
	{
		get
		{
			return changeType_;
		}
		set
		{
			changeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IntValue
	{
		get
		{
			return intValue_;
		}
		set
		{
			intValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StringValue
	{
		get
		{
			return stringValue_;
		}
		set
		{
			stringValue_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static WorldTeamPlayerInfoChangeNotify Create()
	{
		return new WorldTeamPlayerInfoChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerInfoChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerInfoChangeNotify(WorldTeamPlayerInfoChangeNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		changeType_ = other.changeType_;
		intValue_ = other.intValue_;
		stringValue_ = other.stringValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerInfoChangeNotify Clone()
	{
		return new WorldTeamPlayerInfoChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WorldTeamPlayerInfoChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WorldTeamPlayerInfoChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (ChangeType != other.ChangeType)
		{
			return false;
		}
		if (IntValue != other.IntValue)
		{
			return false;
		}
		if (StringValue != other.StringValue)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (ChangeType != WorldTeamPlayerChangeType.Name)
		{
			num ^= ChangeType.GetHashCode();
		}
		if (IntValue != 0)
		{
			num ^= IntValue.GetHashCode();
		}
		if (StringValue.Length != 0)
		{
			num ^= StringValue.GetHashCode();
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
		if (IntValue != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IntValue);
		}
		if (ChangeType != WorldTeamPlayerChangeType.Name)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ChangeType);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PlayerId);
		}
		if (StringValue.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(StringValue);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (ChangeType != WorldTeamPlayerChangeType.Name)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChangeType);
		}
		if (IntValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IntValue);
		}
		if (StringValue.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WorldTeamPlayerInfoChangeNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.ChangeType != WorldTeamPlayerChangeType.Name)
			{
				ChangeType = other.ChangeType;
			}
			if (other.IntValue != 0)
			{
				IntValue = other.IntValue;
			}
			if (other.StringValue.Length != 0)
			{
				StringValue = other.StringValue;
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
			case 16u:
				IntValue = input.ReadInt32();
				break;
			case 80u:
				ChangeType = (WorldTeamPlayerChangeType)input.ReadEnum();
				break;
			case 96u:
				PlayerId = input.ReadInt32();
				break;
			case 114u:
				StringValue = input.ReadString();
				break;
			}
		}
	}
}
