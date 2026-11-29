using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseTrapSelfDestructCtxPb : IMessage<TrapDefenseTrapSelfDestructCtxPb>, IMessage, IEquatable<TrapDefenseTrapSelfDestructCtxPb>, IDeepCloneable<TrapDefenseTrapSelfDestructCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DamagedGridCellsFieldNumber = 1;

	private static readonly FieldCodec<GridPlacementPbInfo> _repeated_damagedGridCells_codec = FieldCodec.ForMessage<GridPlacementPbInfo>(10u, GridPlacementPbInfo.Parser);

	private readonly RepeatedField<GridPlacementPbInfo> damagedGridCells_ = new RepeatedField<GridPlacementPbInfo>();

	public const int FireCountFieldNumber = 2;

	private int fireCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GridPlacementPbInfo> DamagedGridCells => damagedGridCells_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FireCount
	{
		get
		{
			return fireCount_;
		}
		set
		{
			fireCount_ = value;
		}
	}

	public static TrapDefenseTrapSelfDestructCtxPb Create()
	{
		return new TrapDefenseTrapSelfDestructCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTrapSelfDestructCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTrapSelfDestructCtxPb(TrapDefenseTrapSelfDestructCtxPb other)
		: this()
	{
		damagedGridCells_ = other.damagedGridCells_.Clone();
		fireCount_ = other.fireCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTrapSelfDestructCtxPb Clone()
	{
		return new TrapDefenseTrapSelfDestructCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseTrapSelfDestructCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseTrapSelfDestructCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!damagedGridCells_.Equals(other.damagedGridCells_))
		{
			return false;
		}
		if (FireCount != other.FireCount)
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
		num ^= ((object)damagedGridCells_).GetHashCode();
		if (FireCount != 0)
		{
			num ^= FireCount.GetHashCode();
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
		damagedGridCells_.WriteTo(ref output, _repeated_damagedGridCells_codec);
		if (FireCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FireCount);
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
		num += damagedGridCells_.CalculateSize(_repeated_damagedGridCells_codec);
		if (FireCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FireCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseTrapSelfDestructCtxPb other)
	{
		if (other != null)
		{
			damagedGridCells_.Add((IEnumerable<GridPlacementPbInfo>)other.damagedGridCells_);
			if (other.FireCount != 0)
			{
				FireCount = other.FireCount;
			}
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
			case 10u:
				damagedGridCells_.AddEntriesFrom(ref input, _repeated_damagedGridCells_codec);
				break;
			case 16u:
				FireCount = input.ReadInt32();
				break;
			}
		}
	}
}
