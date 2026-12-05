using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CombinePartInfo : IMessage<CombinePartInfo>, IMessage, IEquatable<CombinePartInfo>, IDeepCloneable<CombinePartInfo>, IBufferMessage
{
	private static readonly MessageParser<CombinePartInfo> _parser = new MessageParser<CombinePartInfo>((Func<CombinePartInfo>)(() => new CombinePartInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CombinerEntityIdFieldNumber = 1;

	private long combinerEntityId_;

	public const int OffsetPosFieldNumber = 2;

	private Vector offsetPos_;

	public const int OffsetRotateFieldNumber = 3;

	private Rotator offsetRotate_;

	public const int PartIdFieldNumber = 4;

	private int partId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CombinePartInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CombinerEntityId
	{
		get
		{
			return combinerEntityId_;
		}
		set
		{
			combinerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector OffsetPos
	{
		get
		{
			return offsetPos_;
		}
		set
		{
			offsetPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator OffsetRotate
	{
		get
		{
			return offsetRotate_;
		}
		set
		{
			offsetRotate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	public static CombinePartInfo Create()
	{
		return new CombinePartInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinePartInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinePartInfo(CombinePartInfo other)
		: this()
	{
		combinerEntityId_ = other.combinerEntityId_;
		offsetPos_ = ((other.offsetPos_ != null) ? other.offsetPos_.Clone() : null);
		offsetRotate_ = ((other.offsetRotate_ != null) ? other.offsetRotate_.Clone() : null);
		partId_ = other.partId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinePartInfo Clone()
	{
		return new CombinePartInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombinePartInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombinePartInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CombinerEntityId != other.CombinerEntityId)
		{
			return false;
		}
		if (!object.Equals(OffsetPos, other.OffsetPos))
		{
			return false;
		}
		if (!object.Equals(OffsetRotate, other.OffsetRotate))
		{
			return false;
		}
		if (PartId != other.PartId)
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
		if (CombinerEntityId != 0L)
		{
			num ^= CombinerEntityId.GetHashCode();
		}
		if (offsetPos_ != null)
		{
			num ^= OffsetPos.GetHashCode();
		}
		if (offsetRotate_ != null)
		{
			num ^= OffsetRotate.GetHashCode();
		}
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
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
		if (CombinerEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(CombinerEntityId);
		}
		if (offsetPos_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)OffsetPos);
		}
		if (offsetRotate_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)OffsetRotate);
		}
		if (PartId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PartId);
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
		if (CombinerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CombinerEntityId);
		}
		if (offsetPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OffsetPos);
		}
		if (offsetRotate_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OffsetRotate);
		}
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombinePartInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CombinerEntityId != 0L)
		{
			CombinerEntityId = other.CombinerEntityId;
		}
		if (other.offsetPos_ != null)
		{
			if (offsetPos_ == null)
			{
				OffsetPos = new Vector();
			}
			OffsetPos.MergeFrom(other.OffsetPos);
		}
		if (other.offsetRotate_ != null)
		{
			if (offsetRotate_ == null)
			{
				OffsetRotate = new Rotator();
			}
			OffsetRotate.MergeFrom(other.OffsetRotate);
		}
		if (other.PartId != 0)
		{
			PartId = other.PartId;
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
				CombinerEntityId = input.ReadInt64();
				break;
			case 18u:
				if (offsetPos_ == null)
				{
					OffsetPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)OffsetPos);
				break;
			case 26u:
				if (offsetRotate_ == null)
				{
					OffsetRotate = new Rotator();
				}
				input.ReadMessage((IMessage)(object)OffsetRotate);
				break;
			case 32u:
				PartId = input.ReadInt32();
				break;
			}
		}
	}
}
