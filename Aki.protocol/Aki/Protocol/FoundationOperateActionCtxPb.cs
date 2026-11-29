using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FoundationOperateActionCtxPb : IMessage<FoundationOperateActionCtxPb>, IMessage, IEquatable<FoundationOperateActionCtxPb>, IDeepCloneable<FoundationOperateActionCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityCtxFieldNumber = 1;

	private EntityCtxPb entityCtx_;

	public const int PlayerIdFieldNumber = 2;

	private int playerId_;

	public const int IsTakeOutFieldNumber = 3;

	private bool isTakeOut_;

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
	public bool IsTakeOut
	{
		get
		{
			return isTakeOut_;
		}
		set
		{
			isTakeOut_ = value;
		}
	}

	public static FoundationOperateActionCtxPb Create()
	{
		return new FoundationOperateActionCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationOperateActionCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationOperateActionCtxPb(FoundationOperateActionCtxPb other)
		: this()
	{
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		playerId_ = other.playerId_;
		isTakeOut_ = other.isTakeOut_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationOperateActionCtxPb Clone()
	{
		return new FoundationOperateActionCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoundationOperateActionCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoundationOperateActionCtxPb other)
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
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (IsTakeOut != other.IsTakeOut)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (IsTakeOut)
		{
			num ^= IsTakeOut.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PlayerId);
		}
		if (IsTakeOut)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsTakeOut);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (IsTakeOut)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FoundationOperateActionCtxPb other)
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
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.IsTakeOut)
		{
			IsTakeOut = other.IsTakeOut;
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
			case 16u:
				PlayerId = input.ReadInt32();
				break;
			case 24u:
				IsTakeOut = input.ReadBool();
				break;
			}
		}
	}
}
