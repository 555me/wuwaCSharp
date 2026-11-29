using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DragonPoolConf : IMessage<DragonPoolConf>, IMessage, IEquatable<DragonPoolConf>, IDeepCloneable<DragonPoolConf>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DragonPoolIdFieldNumber = 1;

	private int dragonPoolId_;

	public const int DropIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dropIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dropIds_ = new RepeatedField<int>();

	public const int DropItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemDict> _repeated_dropItems_codec = FieldCodec.ForMessage<ItemDict>(26u, ItemDict.Parser);

	private readonly RepeatedField<ItemDict> dropItems_ = new RepeatedField<ItemDict>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DragonPoolId
	{
		get
		{
			return dragonPoolId_;
		}
		set
		{
			dragonPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DropIds => dropIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ItemDict> DropItems => dropItems_;

	public static DragonPoolConf Create()
	{
		return new DragonPoolConf();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DragonPoolConf()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DragonPoolConf(DragonPoolConf other)
		: this()
	{
		dragonPoolId_ = other.dragonPoolId_;
		dropIds_ = other.dropIds_.Clone();
		dropItems_ = other.dropItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DragonPoolConf Clone()
	{
		return new DragonPoolConf(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DragonPoolConf);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DragonPoolConf other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DragonPoolId != other.DragonPoolId)
		{
			return false;
		}
		if (!dropIds_.Equals(other.dropIds_))
		{
			return false;
		}
		if (!dropItems_.Equals(other.dropItems_))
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
		if (DragonPoolId != 0)
		{
			num ^= DragonPoolId.GetHashCode();
		}
		num ^= ((object)dropIds_).GetHashCode();
		num ^= ((object)dropItems_).GetHashCode();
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
		if (DragonPoolId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DragonPoolId);
		}
		dropIds_.WriteTo(ref output, _repeated_dropIds_codec);
		dropItems_.WriteTo(ref output, _repeated_dropItems_codec);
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
		if (DragonPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DragonPoolId);
		}
		num += dropIds_.CalculateSize(_repeated_dropIds_codec);
		num += dropItems_.CalculateSize(_repeated_dropItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DragonPoolConf other)
	{
		if (other != null)
		{
			if (other.DragonPoolId != 0)
			{
				DragonPoolId = other.DragonPoolId;
			}
			dropIds_.Add((IEnumerable<int>)other.dropIds_);
			dropItems_.Add((IEnumerable<ItemDict>)other.dropItems_);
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
				DragonPoolId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				dropIds_.AddEntriesFrom(ref input, _repeated_dropIds_codec);
				break;
			case 26u:
				dropItems_.AddEntriesFrom(ref input, _repeated_dropItems_codec);
				break;
			}
		}
	}
}
