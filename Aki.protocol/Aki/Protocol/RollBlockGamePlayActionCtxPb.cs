using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RollBlockGamePlayActionCtxPb : IMessage<RollBlockGamePlayActionCtxPb>, IMessage, IEquatable<RollBlockGamePlayActionCtxPb>, IDeepCloneable<RollBlockGamePlayActionCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BehaviorTreeCtxFieldNumber = 1;

	private BehaviorTreeCtxPb behaviorTreeCtx_;

	public const int TypeFieldNumber = 2;

	private RollBlockGameActionType type_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeCtxPb BehaviorTreeCtx
	{
		get
		{
			return behaviorTreeCtx_;
		}
		set
		{
			behaviorTreeCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGameActionType Type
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

	public static RollBlockGamePlayActionCtxPb Create()
	{
		return new RollBlockGamePlayActionCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayActionCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayActionCtxPb(RollBlockGamePlayActionCtxPb other)
		: this()
	{
		behaviorTreeCtx_ = ((other.behaviorTreeCtx_ != null) ? other.behaviorTreeCtx_.Clone() : null);
		type_ = other.type_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayActionCtxPb Clone()
	{
		return new RollBlockGamePlayActionCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RollBlockGamePlayActionCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RollBlockGamePlayActionCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BehaviorTreeCtx, other.BehaviorTreeCtx))
		{
			return false;
		}
		if (Type != other.Type)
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
		if (behaviorTreeCtx_ != null)
		{
			num ^= BehaviorTreeCtx.GetHashCode();
		}
		if (Type != RollBlockGameActionType.RbMidWayExit)
		{
			num ^= Type.GetHashCode();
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
		if (behaviorTreeCtx_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)BehaviorTreeCtx);
		}
		if (Type != RollBlockGameActionType.RbMidWayExit)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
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
		if (behaviorTreeCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BehaviorTreeCtx);
		}
		if (Type != RollBlockGameActionType.RbMidWayExit)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RollBlockGamePlayActionCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.behaviorTreeCtx_ != null)
		{
			if (behaviorTreeCtx_ == null)
			{
				BehaviorTreeCtx = new BehaviorTreeCtxPb();
			}
			BehaviorTreeCtx.MergeFrom(other.BehaviorTreeCtx);
		}
		if (other.Type != RollBlockGameActionType.RbMidWayExit)
		{
			Type = other.Type;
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
				if (behaviorTreeCtx_ == null)
				{
					BehaviorTreeCtx = new BehaviorTreeCtxPb();
				}
				input.ReadMessage((IMessage)(object)BehaviorTreeCtx);
				break;
			case 16u:
				Type = (RollBlockGameActionType)input.ReadEnum();
				break;
			}
		}
	}
}
