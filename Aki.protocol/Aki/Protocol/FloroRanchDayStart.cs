using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchDayStart : IMessage<FloroRanchDayStart>, IMessage, IEquatable<FloroRanchDayStart>, IDeepCloneable<FloroRanchDayStart>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OnStageUnitFieldNumber = 1;

	private static readonly FieldCodec<FloroRanchPlayUnit> _repeated_onStageUnit_codec = FieldCodec.ForMessage<FloroRanchPlayUnit>(10u, FloroRanchPlayUnit.Parser);

	private readonly RepeatedField<FloroRanchPlayUnit> onStageUnit_ = new RepeatedField<FloroRanchPlayUnit>();

	public const int CurDayFieldNumber = 2;

	private int curDay_;

	public const int CurStageFieldNumber = 3;

	private int curStage_;

	public const int IsUnlimitedFieldNumber = 4;

	private bool isUnlimited_;

	public const int RemoveUintIncIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_removeUintIncId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> removeUintIncId_ = new RepeatedField<int>();

	public const int TotalDayFieldNumber = 6;

	private int totalDay_;

	public const int RemainDayFieldNumber = 7;

	private int remainDay_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayUnit> OnStageUnit => onStageUnit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurDay
	{
		get
		{
			return curDay_;
		}
		set
		{
			curDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurStage
	{
		get
		{
			return curStage_;
		}
		set
		{
			curStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlimited
	{
		get
		{
			return isUnlimited_;
		}
		set
		{
			isUnlimited_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemoveUintIncId => removeUintIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalDay
	{
		get
		{
			return totalDay_;
		}
		set
		{
			totalDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainDay
	{
		get
		{
			return remainDay_;
		}
		set
		{
			remainDay_ = value;
		}
	}

	public static FloroRanchDayStart Create()
	{
		return new FloroRanchDayStart();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchDayStart()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchDayStart(FloroRanchDayStart other)
		: this()
	{
		onStageUnit_ = other.onStageUnit_.Clone();
		curDay_ = other.curDay_;
		curStage_ = other.curStage_;
		isUnlimited_ = other.isUnlimited_;
		removeUintIncId_ = other.removeUintIncId_.Clone();
		totalDay_ = other.totalDay_;
		remainDay_ = other.remainDay_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchDayStart Clone()
	{
		return new FloroRanchDayStart(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchDayStart);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchDayStart other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!onStageUnit_.Equals(other.onStageUnit_))
		{
			return false;
		}
		if (CurDay != other.CurDay)
		{
			return false;
		}
		if (CurStage != other.CurStage)
		{
			return false;
		}
		if (IsUnlimited != other.IsUnlimited)
		{
			return false;
		}
		if (!removeUintIncId_.Equals(other.removeUintIncId_))
		{
			return false;
		}
		if (TotalDay != other.TotalDay)
		{
			return false;
		}
		if (RemainDay != other.RemainDay)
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
		num ^= ((object)onStageUnit_).GetHashCode();
		if (CurDay != 0)
		{
			num ^= CurDay.GetHashCode();
		}
		if (CurStage != 0)
		{
			num ^= CurStage.GetHashCode();
		}
		if (IsUnlimited)
		{
			num ^= IsUnlimited.GetHashCode();
		}
		num ^= ((object)removeUintIncId_).GetHashCode();
		if (TotalDay != 0)
		{
			num ^= TotalDay.GetHashCode();
		}
		if (RemainDay != 0)
		{
			num ^= RemainDay.GetHashCode();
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
		onStageUnit_.WriteTo(ref output, _repeated_onStageUnit_codec);
		if (CurDay != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurDay);
		}
		if (CurStage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurStage);
		}
		if (IsUnlimited)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsUnlimited);
		}
		removeUintIncId_.WriteTo(ref output, _repeated_removeUintIncId_codec);
		if (TotalDay != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TotalDay);
		}
		if (RemainDay != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RemainDay);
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
		num += onStageUnit_.CalculateSize(_repeated_onStageUnit_codec);
		if (CurDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDay);
		}
		if (CurStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurStage);
		}
		if (IsUnlimited)
		{
			num += 2;
		}
		num += removeUintIncId_.CalculateSize(_repeated_removeUintIncId_codec);
		if (TotalDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDay);
		}
		if (RemainDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainDay);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchDayStart other)
	{
		if (other != null)
		{
			onStageUnit_.Add((IEnumerable<FloroRanchPlayUnit>)other.onStageUnit_);
			if (other.CurDay != 0)
			{
				CurDay = other.CurDay;
			}
			if (other.CurStage != 0)
			{
				CurStage = other.CurStage;
			}
			if (other.IsUnlimited)
			{
				IsUnlimited = other.IsUnlimited;
			}
			removeUintIncId_.Add((IEnumerable<int>)other.removeUintIncId_);
			if (other.TotalDay != 0)
			{
				TotalDay = other.TotalDay;
			}
			if (other.RemainDay != 0)
			{
				RemainDay = other.RemainDay;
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
				onStageUnit_.AddEntriesFrom(ref input, _repeated_onStageUnit_codec);
				break;
			case 16u:
				CurDay = input.ReadInt32();
				break;
			case 24u:
				CurStage = input.ReadInt32();
				break;
			case 32u:
				IsUnlimited = input.ReadBool();
				break;
			case 40u:
			case 42u:
				removeUintIncId_.AddEntriesFrom(ref input, _repeated_removeUintIncId_codec);
				break;
			case 48u:
				TotalDay = input.ReadInt32();
				break;
			case 56u:
				RemainDay = input.ReadInt32();
				break;
			}
		}
	}
}
