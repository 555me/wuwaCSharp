using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MatchChangeRoleContext : IMessage<MatchChangeRoleContext>, IMessage, IEquatable<MatchChangeRoleContext>, IDeepCloneable<MatchChangeRoleContext>, IBufferMessage
{
	public enum RoleCtxOneofCase
	{
		None,
		AbyssCtx
	}

	private UnknownFieldSet _unknownFields;

	public const int AbyssCtxFieldNumber = 1;

	private object roleCtx_;

	private RoleCtxOneofCase roleCtxCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssMatchChangeRoleContext AbyssCtx
	{
		get
		{
			if (roleCtxCase_ != RoleCtxOneofCase.AbyssCtx)
			{
				return null;
			}
			return (AbyssMatchChangeRoleContext)roleCtx_;
		}
		set
		{
			roleCtx_ = value;
			roleCtxCase_ = ((value != null) ? RoleCtxOneofCase.AbyssCtx : RoleCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleCtxOneofCase RoleCtxCase => roleCtxCase_;

	public static MatchChangeRoleContext Create()
	{
		return new MatchChangeRoleContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleContext(MatchChangeRoleContext other)
		: this()
	{
		if (other.RoleCtxCase == RoleCtxOneofCase.AbyssCtx)
		{
			AbyssCtx = other.AbyssCtx.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleContext Clone()
	{
		return new MatchChangeRoleContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRoleCtx()
	{
		roleCtxCase_ = RoleCtxOneofCase.None;
		roleCtx_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchChangeRoleContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchChangeRoleContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AbyssCtx, other.AbyssCtx))
		{
			return false;
		}
		if (RoleCtxCase != other.RoleCtxCase)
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
		if (roleCtxCase_ == RoleCtxOneofCase.AbyssCtx)
		{
			num ^= AbyssCtx.GetHashCode();
		}
		num ^= (int)roleCtxCase_;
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
		if (roleCtxCase_ == RoleCtxOneofCase.AbyssCtx)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)AbyssCtx);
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
		if (roleCtxCase_ == RoleCtxOneofCase.AbyssCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AbyssCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchChangeRoleContext other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleCtxCase == RoleCtxOneofCase.AbyssCtx)
		{
			if (AbyssCtx == null)
			{
				AbyssCtx = new AbyssMatchChangeRoleContext();
			}
			AbyssCtx.MergeFrom(other.AbyssCtx);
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
			AbyssMatchChangeRoleContext abyssMatchChangeRoleContext = new AbyssMatchChangeRoleContext();
			if (roleCtxCase_ == RoleCtxOneofCase.AbyssCtx)
			{
				abyssMatchChangeRoleContext.MergeFrom(AbyssCtx);
			}
			input.ReadMessage((IMessage)(object)abyssMatchChangeRoleContext);
			AbyssCtx = abyssMatchChangeRoleContext;
		}
	}
}
