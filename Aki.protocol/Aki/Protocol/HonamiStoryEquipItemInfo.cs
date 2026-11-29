using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryEquipItemInfo : IMessage<HonamiStoryEquipItemInfo>, IMessage, IEquatable<HonamiStoryEquipItemInfo>, IDeepCloneable<HonamiStoryEquipItemInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MainPropLibraryIdFieldNumber = 1;

	private int mainPropLibraryId_;

	public const int OriBuffTempIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_oriBuffTempId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> oriBuffTempId_ = new RepeatedField<int>();

	public const int ChildBuffTempIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_childBuffTempId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> childBuffTempId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MainPropLibraryId
	{
		get
		{
			return mainPropLibraryId_;
		}
		set
		{
			mainPropLibraryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> OriBuffTempId => oriBuffTempId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChildBuffTempId => childBuffTempId_;

	public static HonamiStoryEquipItemInfo Create()
	{
		return new HonamiStoryEquipItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEquipItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEquipItemInfo(HonamiStoryEquipItemInfo other)
		: this()
	{
		mainPropLibraryId_ = other.mainPropLibraryId_;
		oriBuffTempId_ = other.oriBuffTempId_.Clone();
		childBuffTempId_ = other.childBuffTempId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEquipItemInfo Clone()
	{
		return new HonamiStoryEquipItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryEquipItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryEquipItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MainPropLibraryId != other.MainPropLibraryId)
		{
			return false;
		}
		if (!oriBuffTempId_.Equals(other.oriBuffTempId_))
		{
			return false;
		}
		if (!childBuffTempId_.Equals(other.childBuffTempId_))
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
		if (MainPropLibraryId != 0)
		{
			num ^= MainPropLibraryId.GetHashCode();
		}
		num ^= ((object)oriBuffTempId_).GetHashCode();
		num ^= ((object)childBuffTempId_).GetHashCode();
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
		if (MainPropLibraryId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MainPropLibraryId);
		}
		oriBuffTempId_.WriteTo(ref output, _repeated_oriBuffTempId_codec);
		childBuffTempId_.WriteTo(ref output, _repeated_childBuffTempId_codec);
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
		if (MainPropLibraryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainPropLibraryId);
		}
		num += oriBuffTempId_.CalculateSize(_repeated_oriBuffTempId_codec);
		num += childBuffTempId_.CalculateSize(_repeated_childBuffTempId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryEquipItemInfo other)
	{
		if (other != null)
		{
			if (other.MainPropLibraryId != 0)
			{
				MainPropLibraryId = other.MainPropLibraryId;
			}
			oriBuffTempId_.Add((IEnumerable<int>)other.oriBuffTempId_);
			childBuffTempId_.Add((IEnumerable<int>)other.childBuffTempId_);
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
				MainPropLibraryId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				oriBuffTempId_.AddEntriesFrom(ref input, _repeated_oriBuffTempId_codec);
				break;
			case 24u:
			case 26u:
				childBuffTempId_.AddEntriesFrom(ref input, _repeated_childBuffTempId_codec);
				break;
			}
		}
	}
}
