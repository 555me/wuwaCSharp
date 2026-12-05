using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ChildQuestNodeFinishActionCtxPb : IMessage<ChildQuestNodeFinishActionCtxPb>, IMessage, IEquatable<ChildQuestNodeFinishActionCtxPb>, IDeepCloneable<ChildQuestNodeFinishActionCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BehaviorTreeCtxFieldNumber = 1;

	private BehaviorTreeCtxPb behaviorTreeCtx_;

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

	public static ChildQuestNodeFinishActionCtxPb Create()
	{
		return new ChildQuestNodeFinishActionCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeFinishActionCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeFinishActionCtxPb(ChildQuestNodeFinishActionCtxPb other)
		: this()
	{
		behaviorTreeCtx_ = ((other.behaviorTreeCtx_ != null) ? other.behaviorTreeCtx_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeFinishActionCtxPb Clone()
	{
		return new ChildQuestNodeFinishActionCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChildQuestNodeFinishActionCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChildQuestNodeFinishActionCtxPb other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChildQuestNodeFinishActionCtxPb other)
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (behaviorTreeCtx_ == null)
			{
				BehaviorTreeCtx = new BehaviorTreeCtxPb();
			}
			input.ReadMessage((IMessage)(object)BehaviorTreeCtx);
		}
	}
}
