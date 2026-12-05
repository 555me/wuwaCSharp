using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AgreeJoinResultRequest)]
public sealed class AgreeJoinResultRequest : IMessage<AgreeJoinResultRequest>, IMessage, IEquatable<AgreeJoinResultRequest>, IDeepCloneable<AgreeJoinResultRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 14;

	private int playerId_;

	public const int ResultFieldNumber = 13;

	private bool result_;

	public const int WayFieldNumber = 6;

	private AgreeJoinWay way_;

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
	public bool Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AgreeJoinWay Way
	{
		get
		{
			return way_;
		}
		set
		{
			way_ = value;
		}
	}

	public static AgreeJoinResultRequest Create()
	{
		return new AgreeJoinResultRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AgreeJoinResultRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AgreeJoinResultRequest(AgreeJoinResultRequest other)
		: this()
	{
		playerId_ = other.playerId_;
		result_ = other.result_;
		way_ = other.way_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AgreeJoinResultRequest Clone()
	{
		return new AgreeJoinResultRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AgreeJoinResultRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AgreeJoinResultRequest other)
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
		if (Result != other.Result)
		{
			return false;
		}
		if (Way != other.Way)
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
		if (Result)
		{
			num ^= Result.GetHashCode();
		}
		if (Way != AgreeJoinWay.ClientActive)
		{
			num ^= Way.GetHashCode();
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
		if (Way != AgreeJoinWay.ClientActive)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)Way);
		}
		if (Result)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(Result);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(PlayerId);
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
		if (Result)
		{
			num += 2;
		}
		if (Way != AgreeJoinWay.ClientActive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Way);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AgreeJoinResultRequest other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Result)
			{
				Result = other.Result;
			}
			if (other.Way != AgreeJoinWay.ClientActive)
			{
				Way = other.Way;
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
			case 48u:
				Way = (AgreeJoinWay)input.ReadEnum();
				break;
			case 104u:
				Result = input.ReadBool();
				break;
			case 112u:
				PlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
