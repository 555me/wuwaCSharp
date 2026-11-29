using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerAreaPb : IMessage<TowerAreaPb>, IMessage, IEquatable<TowerAreaPb>, IDeepCloneable<TowerAreaPb>, IBufferMessage
{
	private static readonly MessageParser<TowerAreaPb> _parser = new MessageParser<TowerAreaPb>((Func<TowerAreaPb>)(() => new TowerAreaPb()));

	private UnknownFieldSet _unknownFields;

	public const int AreaNumFieldNumber = 1;

	private int areaNum_;

	public const int TowerFloorsFieldNumber = 2;

	private static readonly FieldCodec<TowerFloorPb> _repeated_towerFloors_codec = FieldCodec.ForMessage<TowerFloorPb>(18u, TowerFloorPb.Parser);

	private readonly RepeatedField<TowerFloorPb> towerFloors_ = new RepeatedField<TowerFloorPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerAreaPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaNum
	{
		get
		{
			return areaNum_;
		}
		set
		{
			areaNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerFloorPb> TowerFloors => towerFloors_;

	public static TowerAreaPb Create()
	{
		return new TowerAreaPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerAreaPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerAreaPb(TowerAreaPb other)
		: this()
	{
		areaNum_ = other.areaNum_;
		towerFloors_ = other.towerFloors_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerAreaPb Clone()
	{
		return new TowerAreaPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerAreaPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerAreaPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AreaNum != other.AreaNum)
		{
			return false;
		}
		if (!towerFloors_.Equals(other.towerFloors_))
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
		if (AreaNum != 0)
		{
			num ^= AreaNum.GetHashCode();
		}
		num ^= ((object)towerFloors_).GetHashCode();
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
		if (AreaNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AreaNum);
		}
		towerFloors_.WriteTo(ref output, _repeated_towerFloors_codec);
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
		if (AreaNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaNum);
		}
		num += towerFloors_.CalculateSize(_repeated_towerFloors_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerAreaPb other)
	{
		if (other != null)
		{
			if (other.AreaNum != 0)
			{
				AreaNum = other.AreaNum;
			}
			towerFloors_.Add((IEnumerable<TowerFloorPb>)other.towerFloors_);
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
				AreaNum = input.ReadInt32();
				break;
			case 18u:
				towerFloors_.AddEntriesFrom(ref input, _repeated_towerFloors_codec);
				break;
			}
		}
	}
}
