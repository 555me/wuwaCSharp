using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GolemCrackActivityInfo : IMessage<GolemCrackActivityInfo>, IMessage, IEquatable<GolemCrackActivityInfo>, IDeepCloneable<GolemCrackActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GolemCrackLevelInfosFieldNumber = 1;

	private static readonly FieldCodec<GolemCrackLevelInfo> _repeated_golemCrackLevelInfos_codec = FieldCodec.ForMessage<GolemCrackLevelInfo>(10u, GolemCrackLevelInfo.Parser);

	private readonly RepeatedField<GolemCrackLevelInfo> golemCrackLevelInfos_ = new RepeatedField<GolemCrackLevelInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GolemCrackLevelInfo> GolemCrackLevelInfos => golemCrackLevelInfos_;

	public static GolemCrackActivityInfo Create()
	{
		return new GolemCrackActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GolemCrackActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GolemCrackActivityInfo(GolemCrackActivityInfo other)
		: this()
	{
		golemCrackLevelInfos_ = other.golemCrackLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GolemCrackActivityInfo Clone()
	{
		return new GolemCrackActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GolemCrackActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GolemCrackActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!golemCrackLevelInfos_.Equals(other.golemCrackLevelInfos_))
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
		num ^= ((object)golemCrackLevelInfos_).GetHashCode();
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
		golemCrackLevelInfos_.WriteTo(ref output, _repeated_golemCrackLevelInfos_codec);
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
		num += golemCrackLevelInfos_.CalculateSize(_repeated_golemCrackLevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GolemCrackActivityInfo other)
	{
		if (other != null)
		{
			golemCrackLevelInfos_.Add((IEnumerable<GolemCrackLevelInfo>)other.golemCrackLevelInfos_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				golemCrackLevelInfos_.AddEntriesFrom(ref input, _repeated_golemCrackLevelInfos_codec);
			}
		}
	}
}
