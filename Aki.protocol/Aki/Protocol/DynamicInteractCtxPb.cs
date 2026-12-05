using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DynamicInteractCtxPb : IMessage<DynamicInteractCtxPb>, IMessage, IEquatable<DynamicInteractCtxPb>, IDeepCloneable<DynamicInteractCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityCtxFieldNumber = 1;

	private EntityCtxPb entityCtx_;

	public const int OptionGuidFieldNumber = 2;

	private string optionGuid_ = "";

	public const int FinalOptionCtxFieldNumber = 3;

	private GameCtxPb finalOptionCtx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCtxPb EntityCtx
	{
		get
		{
			return entityCtx_;
		}
		set
		{
			entityCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OptionGuid
	{
		get
		{
			return optionGuid_;
		}
		set
		{
			optionGuid_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb FinalOptionCtx
	{
		get
		{
			return finalOptionCtx_;
		}
		set
		{
			finalOptionCtx_ = value;
		}
	}

	public static DynamicInteractCtxPb Create()
	{
		return new DynamicInteractCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicInteractCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicInteractCtxPb(DynamicInteractCtxPb other)
		: this()
	{
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		optionGuid_ = other.optionGuid_;
		finalOptionCtx_ = ((other.finalOptionCtx_ != null) ? other.finalOptionCtx_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicInteractCtxPb Clone()
	{
		return new DynamicInteractCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DynamicInteractCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DynamicInteractCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EntityCtx, other.EntityCtx))
		{
			return false;
		}
		if (OptionGuid != other.OptionGuid)
		{
			return false;
		}
		if (!object.Equals(FinalOptionCtx, other.FinalOptionCtx))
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
		if (entityCtx_ != null)
		{
			num ^= EntityCtx.GetHashCode();
		}
		if (OptionGuid.Length != 0)
		{
			num ^= OptionGuid.GetHashCode();
		}
		if (finalOptionCtx_ != null)
		{
			num ^= FinalOptionCtx.GetHashCode();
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
		if (entityCtx_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)EntityCtx);
		}
		if (OptionGuid.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(OptionGuid);
		}
		if (finalOptionCtx_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)FinalOptionCtx);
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
		if (entityCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityCtx);
		}
		if (OptionGuid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OptionGuid);
		}
		if (finalOptionCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FinalOptionCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DynamicInteractCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.entityCtx_ != null)
		{
			if (entityCtx_ == null)
			{
				EntityCtx = new EntityCtxPb();
			}
			EntityCtx.MergeFrom(other.EntityCtx);
		}
		if (other.OptionGuid.Length != 0)
		{
			OptionGuid = other.OptionGuid;
		}
		if (other.finalOptionCtx_ != null)
		{
			if (finalOptionCtx_ == null)
			{
				FinalOptionCtx = new GameCtxPb();
			}
			FinalOptionCtx.MergeFrom(other.FinalOptionCtx);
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
				if (entityCtx_ == null)
				{
					EntityCtx = new EntityCtxPb();
				}
				input.ReadMessage((IMessage)(object)EntityCtx);
				break;
			case 18u:
				OptionGuid = input.ReadString();
				break;
			case 26u:
				if (finalOptionCtx_ == null)
				{
					FinalOptionCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)FinalOptionCtx);
				break;
			}
		}
	}
}
