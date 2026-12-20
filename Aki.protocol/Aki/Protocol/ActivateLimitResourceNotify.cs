using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActivateLimitResourceNotify)]
public sealed class ActivateLimitResourceNotify : IMessage<ActivateLimitResourceNotify>, IMessage, IEquatable<ActivateLimitResourceNotify>, IDeepCloneable<ActivateLimitResourceNotify>, IBufferMessage
{
	public enum ResourceOneofCase
	{
		None = 0,
		MbResource = 13
	}

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 2;

	private LimitResourceType type_;

	public const int OpFieldNumber = 5;

	private LimitResourceOpType op_;

	public const int MbResourceFieldNumber = 13;

	private object resource_;

	private ResourceOneofCase resourceCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LimitResourceType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LimitResourceOpType Op
	{
		get
		{
			return op_;
		}
		set
		{
			op_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBMechaBubbleData MbResource
	{
		get
		{
			if (resourceCase_ != ResourceOneofCase.MbResource)
			{
				return null;
			}
			return (PBMechaBubbleData)resource_;
		}
		set
		{
			resource_ = value;
			resourceCase_ = ((value != null) ? ResourceOneofCase.MbResource : ResourceOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResourceOneofCase ResourceCase => resourceCase_;

	public static ActivateLimitResourceNotify Create()
	{
		return new ActivateLimitResourceNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateLimitResourceNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateLimitResourceNotify(ActivateLimitResourceNotify other)
		: this()
	{
		type_ = other.type_;
		op_ = other.op_;
		if (other.ResourceCase == ResourceOneofCase.MbResource)
		{
			MbResource = other.MbResource.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateLimitResourceNotify Clone()
	{
		return new ActivateLimitResourceNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResource()
	{
		resourceCase_ = ResourceOneofCase.None;
		resource_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivateLimitResourceNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivateLimitResourceNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Op != other.Op)
		{
			return false;
		}
		if (!object.Equals(MbResource, other.MbResource))
		{
			return false;
		}
		if (ResourceCase != other.ResourceCase)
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
		if (Type != LimitResourceType.MechaBubble)
		{
			num ^= Type.GetHashCode();
		}
		if (Op != LimitResourceOpType.LropAdd)
		{
			num ^= Op.GetHashCode();
		}
		if (resourceCase_ == ResourceOneofCase.MbResource)
		{
			num ^= MbResource.GetHashCode();
		}
		num ^= (int)resourceCase_;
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
		if (Type != LimitResourceType.MechaBubble)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (Op != LimitResourceOpType.LropAdd)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Op);
		}
		if (resourceCase_ == ResourceOneofCase.MbResource)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)MbResource);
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
		if (Type != LimitResourceType.MechaBubble)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Op != LimitResourceOpType.LropAdd)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Op);
		}
		if (resourceCase_ == ResourceOneofCase.MbResource)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MbResource);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivateLimitResourceNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != LimitResourceType.MechaBubble)
		{
			Type = other.Type;
		}
		if (other.Op != LimitResourceOpType.LropAdd)
		{
			Op = other.Op;
		}
		if (other.ResourceCase == ResourceOneofCase.MbResource)
		{
			if (MbResource == null)
			{
				MbResource = new PBMechaBubbleData();
			}
			MbResource.MergeFrom(other.MbResource);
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
			case 16u:
				Type = (LimitResourceType)input.ReadEnum();
				break;
			case 40u:
				Op = (LimitResourceOpType)input.ReadEnum();
				break;
			case 106u:
			{
				PBMechaBubbleData pBMechaBubbleData = new PBMechaBubbleData();
				if (resourceCase_ == ResourceOneofCase.MbResource)
				{
					pBMechaBubbleData.MergeFrom(MbResource);
				}
				input.ReadMessage((IMessage)(object)pBMechaBubbleData);
				MbResource = pBMechaBubbleData;
				break;
			}
			}
		}
	}
}
