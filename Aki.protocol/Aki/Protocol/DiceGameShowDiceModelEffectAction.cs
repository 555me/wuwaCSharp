using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameShowDiceModelEffectAction : IMessage<DiceGameShowDiceModelEffectAction>, IMessage, IEquatable<DiceGameShowDiceModelEffectAction>, IDeepCloneable<DiceGameShowDiceModelEffectAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShowTypeFieldNumber = 1;

	private DiceGameDiceShowType showType_;

	public const int UnitIncIdFieldNumber = 2;

	private int unitIncId_;

	public const int UnitIncIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unitIncIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unitIncIdList_ = new RepeatedField<int>();

	public const int ClearTypeFieldNumber = 4;

	private DiceGameDiceShowClearType clearType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameDiceShowType ShowType
	{
		get
		{
			return showType_;
		}
		set
		{
			showType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnitIncId
	{
		get
		{
			return unitIncId_;
		}
		set
		{
			unitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnitIncIdList => unitIncIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameDiceShowClearType ClearType
	{
		get
		{
			return clearType_;
		}
		set
		{
			clearType_ = value;
		}
	}

	public static DiceGameShowDiceModelEffectAction Create()
	{
		return new DiceGameShowDiceModelEffectAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameShowDiceModelEffectAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameShowDiceModelEffectAction(DiceGameShowDiceModelEffectAction other)
		: this()
	{
		showType_ = other.showType_;
		unitIncId_ = other.unitIncId_;
		unitIncIdList_ = other.unitIncIdList_.Clone();
		clearType_ = other.clearType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameShowDiceModelEffectAction Clone()
	{
		return new DiceGameShowDiceModelEffectAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameShowDiceModelEffectAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameShowDiceModelEffectAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShowType != other.ShowType)
		{
			return false;
		}
		if (UnitIncId != other.UnitIncId)
		{
			return false;
		}
		if (!unitIncIdList_.Equals(other.unitIncIdList_))
		{
			return false;
		}
		if (ClearType != other.ClearType)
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
		if (ShowType != DiceGameDiceShowType.DiceShowTypeDirectDamage)
		{
			num ^= ShowType.GetHashCode();
		}
		if (UnitIncId != 0)
		{
			num ^= UnitIncId.GetHashCode();
		}
		num ^= ((object)unitIncIdList_).GetHashCode();
		if (ClearType != DiceGameDiceShowClearType.DiceGameOnce)
		{
			num ^= ClearType.GetHashCode();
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
		if (ShowType != DiceGameDiceShowType.DiceShowTypeDirectDamage)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ShowType);
		}
		if (UnitIncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(UnitIncId);
		}
		unitIncIdList_.WriteTo(ref output, _repeated_unitIncIdList_codec);
		if (ClearType != DiceGameDiceShowClearType.DiceGameOnce)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ClearType);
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
		if (ShowType != DiceGameDiceShowType.DiceShowTypeDirectDamage)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (UnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitIncId);
		}
		num += unitIncIdList_.CalculateSize(_repeated_unitIncIdList_codec);
		if (ClearType != DiceGameDiceShowClearType.DiceGameOnce)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ClearType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameShowDiceModelEffectAction other)
	{
		if (other != null)
		{
			if (other.ShowType != DiceGameDiceShowType.DiceShowTypeDirectDamage)
			{
				ShowType = other.ShowType;
			}
			if (other.UnitIncId != 0)
			{
				UnitIncId = other.UnitIncId;
			}
			unitIncIdList_.Add((IEnumerable<int>)other.unitIncIdList_);
			if (other.ClearType != DiceGameDiceShowClearType.DiceGameOnce)
			{
				ClearType = other.ClearType;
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
			case 8u:
				ShowType = (DiceGameDiceShowType)input.ReadEnum();
				break;
			case 16u:
				UnitIncId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				unitIncIdList_.AddEntriesFrom(ref input, _repeated_unitIncIdList_codec);
				break;
			case 32u:
				ClearType = (DiceGameDiceShowClearType)input.ReadEnum();
				break;
			}
		}
	}
}
