using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaAccumulateInfo : IMessage<GachaAccumulateInfo>, IMessage, IEquatable<GachaAccumulateInfo>, IDeepCloneable<GachaAccumulateInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GachaAccumulateIdFieldNumber = 1;

	private int gachaAccumulateId_;

	public const int GachaAccumulateGroupInfoFieldNumber = 2;

	private GachaAccumulateGroupInfo gachaAccumulateGroupInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GachaAccumulateId
	{
		get
		{
			return gachaAccumulateId_;
		}
		set
		{
			gachaAccumulateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateGroupInfo GachaAccumulateGroupInfo
	{
		get
		{
			return gachaAccumulateGroupInfo_;
		}
		set
		{
			gachaAccumulateGroupInfo_ = value;
		}
	}

	public static GachaAccumulateInfo Create()
	{
		return new GachaAccumulateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateInfo(GachaAccumulateInfo other)
		: this()
	{
		gachaAccumulateId_ = other.gachaAccumulateId_;
		gachaAccumulateGroupInfo_ = ((other.gachaAccumulateGroupInfo_ != null) ? other.gachaAccumulateGroupInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateInfo Clone()
	{
		return new GachaAccumulateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaAccumulateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaAccumulateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GachaAccumulateId != other.GachaAccumulateId)
		{
			return false;
		}
		if (!object.Equals(GachaAccumulateGroupInfo, other.GachaAccumulateGroupInfo))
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
		if (GachaAccumulateId != 0)
		{
			num ^= GachaAccumulateId.GetHashCode();
		}
		if (gachaAccumulateGroupInfo_ != null)
		{
			num ^= GachaAccumulateGroupInfo.GetHashCode();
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
		if (GachaAccumulateId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GachaAccumulateId);
		}
		if (gachaAccumulateGroupInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GachaAccumulateGroupInfo);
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
		if (GachaAccumulateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GachaAccumulateId);
		}
		if (gachaAccumulateGroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GachaAccumulateGroupInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaAccumulateInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.GachaAccumulateId != 0)
		{
			GachaAccumulateId = other.GachaAccumulateId;
		}
		if (other.gachaAccumulateGroupInfo_ != null)
		{
			if (gachaAccumulateGroupInfo_ == null)
			{
				GachaAccumulateGroupInfo = new GachaAccumulateGroupInfo();
			}
			GachaAccumulateGroupInfo.MergeFrom(other.GachaAccumulateGroupInfo);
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
			case 8u:
				GachaAccumulateId = input.ReadInt32();
				break;
			case 18u:
				if (gachaAccumulateGroupInfo_ == null)
				{
					GachaAccumulateGroupInfo = new GachaAccumulateGroupInfo();
				}
				input.ReadMessage((IMessage)(object)GachaAccumulateGroupInfo);
				break;
			}
		}
	}
}
