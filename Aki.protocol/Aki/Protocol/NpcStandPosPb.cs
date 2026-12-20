using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcStandPosPb : IMessage<NpcStandPosPb>, IMessage, IEquatable<NpcStandPosPb>, IDeepCloneable<NpcStandPosPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StandOffsetFieldNumber = 1;

	private Vector standOffset_;

	public const int StandYawFieldNumber = 2;

	private int standYaw_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector StandOffset
	{
		get
		{
			return standOffset_;
		}
		set
		{
			standOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StandYaw
	{
		get
		{
			return standYaw_;
		}
		set
		{
			standYaw_ = value;
		}
	}

	public static NpcStandPosPb Create()
	{
		return new NpcStandPosPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcStandPosPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcStandPosPb(NpcStandPosPb other)
		: this()
	{
		standOffset_ = ((other.standOffset_ != null) ? other.standOffset_.Clone() : null);
		standYaw_ = other.standYaw_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcStandPosPb Clone()
	{
		return new NpcStandPosPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcStandPosPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcStandPosPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(StandOffset, other.StandOffset))
		{
			return false;
		}
		if (StandYaw != other.StandYaw)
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
		if (standOffset_ != null)
		{
			num ^= StandOffset.GetHashCode();
		}
		if (StandYaw != 0)
		{
			num ^= StandYaw.GetHashCode();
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
		if (standOffset_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)StandOffset);
		}
		if (StandYaw != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StandYaw);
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
		if (standOffset_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StandOffset);
		}
		if (StandYaw != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StandYaw);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcStandPosPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.standOffset_ != null)
		{
			if (standOffset_ == null)
			{
				StandOffset = new Vector();
			}
			StandOffset.MergeFrom(other.StandOffset);
		}
		if (other.StandYaw != 0)
		{
			StandYaw = other.StandYaw;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (standOffset_ == null)
				{
					StandOffset = new Vector();
				}
				input.ReadMessage((IMessage)(object)StandOffset);
				break;
			case 16u:
				StandYaw = input.ReadInt32();
				break;
			}
		}
	}
}
