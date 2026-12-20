using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SelectBabelActivityDeTermRequest)]
public sealed class SelectBabelActivityDeTermRequest : IMessage<SelectBabelActivityDeTermRequest>, IMessage, IEquatable<SelectBabelActivityDeTermRequest>, IDeepCloneable<SelectBabelActivityDeTermRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BabelTowerLevelIdFieldNumber = 10;

	private int babelTowerLevelId_;

	public const int BabelDeTermIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_babelDeTermId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> babelDeTermId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BabelTowerLevelId
	{
		get
		{
			return babelTowerLevelId_;
		}
		set
		{
			babelTowerLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BabelDeTermId => babelDeTermId_;

	public static SelectBabelActivityDeTermRequest Create()
	{
		return new SelectBabelActivityDeTermRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectBabelActivityDeTermRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectBabelActivityDeTermRequest(SelectBabelActivityDeTermRequest other)
		: this()
	{
		babelTowerLevelId_ = other.babelTowerLevelId_;
		babelDeTermId_ = other.babelDeTermId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectBabelActivityDeTermRequest Clone()
	{
		return new SelectBabelActivityDeTermRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SelectBabelActivityDeTermRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SelectBabelActivityDeTermRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BabelTowerLevelId != other.BabelTowerLevelId)
		{
			return false;
		}
		if (!babelDeTermId_.Equals(other.babelDeTermId_))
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
		if (BabelTowerLevelId != 0)
		{
			num ^= BabelTowerLevelId.GetHashCode();
		}
		num ^= ((object)babelDeTermId_).GetHashCode();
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
		if (BabelTowerLevelId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(BabelTowerLevelId);
		}
		babelDeTermId_.WriteTo(ref output, _repeated_babelDeTermId_codec);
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
		if (BabelTowerLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BabelTowerLevelId);
		}
		num += babelDeTermId_.CalculateSize(_repeated_babelDeTermId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SelectBabelActivityDeTermRequest other)
	{
		if (other != null)
		{
			if (other.BabelTowerLevelId != 0)
			{
				BabelTowerLevelId = other.BabelTowerLevelId;
			}
			babelDeTermId_.Add((IEnumerable<int>)other.babelDeTermId_);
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
			case 80u:
				BabelTowerLevelId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				babelDeTermId_.AddEntriesFrom(ref input, _repeated_babelDeTermId_codec);
				break;
			}
		}
	}
}
