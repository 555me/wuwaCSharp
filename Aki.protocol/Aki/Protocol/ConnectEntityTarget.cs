using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConnectEntityTarget : IMessage<ConnectEntityTarget>, IMessage, IEquatable<ConnectEntityTarget>, IDeepCloneable<ConnectEntityTarget>, IBufferMessage
{
	private static readonly MessageParser<ConnectEntityTarget> _parser = new MessageParser<ConnectEntityTarget>((Func<ConnectEntityTarget>)(() => new ConnectEntityTarget()));

	private UnknownFieldSet _unknownFields;

	public const int TargetIdFieldNumber = 1;

	private long targetId_;

	public const int ConnectPortalIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_connectPortalIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> connectPortalIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConnectEntityTarget> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetId
	{
		get
		{
			return targetId_;
		}
		set
		{
			targetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> ConnectPortalIds => connectPortalIds_;

	public static ConnectEntityTarget Create()
	{
		return new ConnectEntityTarget();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityTarget()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityTarget(ConnectEntityTarget other)
		: this()
	{
		targetId_ = other.targetId_;
		connectPortalIds_ = other.connectPortalIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityTarget Clone()
	{
		return new ConnectEntityTarget(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConnectEntityTarget);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConnectEntityTarget other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetId != other.TargetId)
		{
			return false;
		}
		if (!connectPortalIds_.Equals(other.connectPortalIds_))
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
		if (TargetId != 0L)
		{
			num ^= TargetId.GetHashCode();
		}
		num ^= ((object)connectPortalIds_).GetHashCode();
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
		if (TargetId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(TargetId);
		}
		connectPortalIds_.WriteTo(ref output, _repeated_connectPortalIds_codec);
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
		if (TargetId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetId);
		}
		num += connectPortalIds_.CalculateSize(_repeated_connectPortalIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConnectEntityTarget other)
	{
		if (other != null)
		{
			if (other.TargetId != 0L)
			{
				TargetId = other.TargetId;
			}
			connectPortalIds_.Add((IEnumerable<long>)other.connectPortalIds_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				TargetId = input.ReadInt64();
				break;
			case 16u:
			case 18u:
				connectPortalIds_.AddEntriesFrom(ref input, _repeated_connectPortalIds_codec);
				break;
			}
		}
	}
}
