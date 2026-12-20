using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WanderingTrailsBranchUpdateNotify)]
public sealed class WanderingTrailsBranchUpdateNotify : IMessage<WanderingTrailsBranchUpdateNotify>, IMessage, IEquatable<WanderingTrailsBranchUpdateNotify>, IDeepCloneable<WanderingTrailsBranchUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BranchesFieldNumber = 7;

	private static readonly FieldCodec<WanderingTrailsBranchInfo> _repeated_branches_codec = FieldCodec.ForMessage<WanderingTrailsBranchInfo>(58u, WanderingTrailsBranchInfo.Parser);

	private readonly RepeatedField<WanderingTrailsBranchInfo> branches_ = new RepeatedField<WanderingTrailsBranchInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WanderingTrailsBranchInfo> Branches => branches_;

	public static WanderingTrailsBranchUpdateNotify Create()
	{
		return new WanderingTrailsBranchUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsBranchUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsBranchUpdateNotify(WanderingTrailsBranchUpdateNotify other)
		: this()
	{
		branches_ = other.branches_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsBranchUpdateNotify Clone()
	{
		return new WanderingTrailsBranchUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WanderingTrailsBranchUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WanderingTrailsBranchUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!branches_.Equals(other.branches_))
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
		num ^= ((object)branches_).GetHashCode();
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
		branches_.WriteTo(ref output, _repeated_branches_codec);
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
		num += branches_.CalculateSize(_repeated_branches_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WanderingTrailsBranchUpdateNotify other)
	{
		if (other != null)
		{
			branches_.Add((IEnumerable<WanderingTrailsBranchInfo>)other.branches_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			if (num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				branches_.AddEntriesFrom(ref input, _repeated_branches_codec);
			}
		}
	}
}
