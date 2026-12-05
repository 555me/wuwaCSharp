using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerLoadSubLevelStepPbData : IMessage<RoleTowerLoadSubLevelStepPbData>, IMessage, IEquatable<RoleTowerLoadSubLevelStepPbData>, IDeepCloneable<RoleTowerLoadSubLevelStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LoadSubLevelsFieldNumber = 7;

	private static readonly FieldCodec<string> _repeated_loadSubLevels_codec = FieldCodec.ForString(58u);

	private readonly RepeatedField<string> loadSubLevels_ = new RepeatedField<string>();

	public const int UnLoadSubLevelsFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_unLoadSubLevels_codec = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> unLoadSubLevels_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> LoadSubLevels => loadSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> UnLoadSubLevels => unLoadSubLevels_;

	public static RoleTowerLoadSubLevelStepPbData Create()
	{
		return new RoleTowerLoadSubLevelStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerLoadSubLevelStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerLoadSubLevelStepPbData(RoleTowerLoadSubLevelStepPbData other)
		: this()
	{
		loadSubLevels_ = other.loadSubLevels_.Clone();
		unLoadSubLevels_ = other.unLoadSubLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerLoadSubLevelStepPbData Clone()
	{
		return new RoleTowerLoadSubLevelStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerLoadSubLevelStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerLoadSubLevelStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!loadSubLevels_.Equals(other.loadSubLevels_))
		{
			return false;
		}
		if (!unLoadSubLevels_.Equals(other.unLoadSubLevels_))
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
		num ^= ((object)loadSubLevels_).GetHashCode();
		num ^= ((object)unLoadSubLevels_).GetHashCode();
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
		loadSubLevels_.WriteTo(ref output, _repeated_loadSubLevels_codec);
		unLoadSubLevels_.WriteTo(ref output, _repeated_unLoadSubLevels_codec);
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
		num += loadSubLevels_.CalculateSize(_repeated_loadSubLevels_codec);
		num += unLoadSubLevels_.CalculateSize(_repeated_unLoadSubLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerLoadSubLevelStepPbData other)
	{
		if (other != null)
		{
			loadSubLevels_.Add((IEnumerable<string>)other.loadSubLevels_);
			unLoadSubLevels_.Add((IEnumerable<string>)other.unLoadSubLevels_);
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
			case 58u:
				loadSubLevels_.AddEntriesFrom(ref input, _repeated_loadSubLevels_codec);
				break;
			case 66u:
				unLoadSubLevels_.AddEntriesFrom(ref input, _repeated_unLoadSubLevels_codec);
				break;
			}
		}
	}
}
