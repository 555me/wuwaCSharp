using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JigsawFoundationMatchedConditionActionCtxPb : IMessage<JigsawFoundationMatchedConditionActionCtxPb>, IMessage, IEquatable<JigsawFoundationMatchedConditionActionCtxPb>, IDeepCloneable<JigsawFoundationMatchedConditionActionCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityCtxFieldNumber = 1;

	private EntityCtxPb entityCtx_;

	public const int MatchedIndexFieldNumber = 2;

	private int matchedIndex_;

	public const int ConditionIndexFieldNumber = 3;

	private int conditionIndex_;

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
	public int MatchedIndex
	{
		get
		{
			return matchedIndex_;
		}
		set
		{
			matchedIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionIndex
	{
		get
		{
			return conditionIndex_;
		}
		set
		{
			conditionIndex_ = value;
		}
	}

	public static JigsawFoundationMatchedConditionActionCtxPb Create()
	{
		return new JigsawFoundationMatchedConditionActionCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JigsawFoundationMatchedConditionActionCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JigsawFoundationMatchedConditionActionCtxPb(JigsawFoundationMatchedConditionActionCtxPb other)
		: this()
	{
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		matchedIndex_ = other.matchedIndex_;
		conditionIndex_ = other.conditionIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JigsawFoundationMatchedConditionActionCtxPb Clone()
	{
		return new JigsawFoundationMatchedConditionActionCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JigsawFoundationMatchedConditionActionCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JigsawFoundationMatchedConditionActionCtxPb other)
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
		if (MatchedIndex != other.MatchedIndex)
		{
			return false;
		}
		if (ConditionIndex != other.ConditionIndex)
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
		if (MatchedIndex != 0)
		{
			num ^= MatchedIndex.GetHashCode();
		}
		if (ConditionIndex != 0)
		{
			num ^= ConditionIndex.GetHashCode();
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
		if (MatchedIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MatchedIndex);
		}
		if (ConditionIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConditionIndex);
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
		if (MatchedIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchedIndex);
		}
		if (ConditionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JigsawFoundationMatchedConditionActionCtxPb other)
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
		if (other.MatchedIndex != 0)
		{
			MatchedIndex = other.MatchedIndex;
		}
		if (other.ConditionIndex != 0)
		{
			ConditionIndex = other.ConditionIndex;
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
				MatchedIndex = input.ReadInt32();
				break;
			case 24u:
				ConditionIndex = input.ReadInt32();
				break;
			}
		}
	}
}
