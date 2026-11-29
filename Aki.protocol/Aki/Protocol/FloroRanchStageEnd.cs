using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchStageEnd : IMessage<FloroRanchStageEnd>, IMessage, IEquatable<FloroRanchStageEnd>, IDeepCloneable<FloroRanchStageEnd>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WinFieldNumber = 1;

	private bool win_;

	public const int TotalCoinFieldNumber = 2;

	private long totalCoin_;

	public const int EnableUnlimitedModeFieldNumber = 3;

	private bool enableUnlimitedMode_;

	public const int IsLastStageFieldNumber = 4;

	private bool isLastStage_;

	public const int IsUnlimitedModeFieldNumber = 5;

	private bool isUnlimitedMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Win
	{
		get
		{
			return win_;
		}
		set
		{
			win_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalCoin
	{
		get
		{
			return totalCoin_;
		}
		set
		{
			totalCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableUnlimitedMode
	{
		get
		{
			return enableUnlimitedMode_;
		}
		set
		{
			enableUnlimitedMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLastStage
	{
		get
		{
			return isLastStage_;
		}
		set
		{
			isLastStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlimitedMode
	{
		get
		{
			return isUnlimitedMode_;
		}
		set
		{
			isUnlimitedMode_ = value;
		}
	}

	public static FloroRanchStageEnd Create()
	{
		return new FloroRanchStageEnd();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageEnd()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageEnd(FloroRanchStageEnd other)
		: this()
	{
		win_ = other.win_;
		totalCoin_ = other.totalCoin_;
		enableUnlimitedMode_ = other.enableUnlimitedMode_;
		isLastStage_ = other.isLastStage_;
		isUnlimitedMode_ = other.isUnlimitedMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageEnd Clone()
	{
		return new FloroRanchStageEnd(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchStageEnd);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchStageEnd other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Win != other.Win)
		{
			return false;
		}
		if (TotalCoin != other.TotalCoin)
		{
			return false;
		}
		if (EnableUnlimitedMode != other.EnableUnlimitedMode)
		{
			return false;
		}
		if (IsLastStage != other.IsLastStage)
		{
			return false;
		}
		if (IsUnlimitedMode != other.IsUnlimitedMode)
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
		if (Win)
		{
			num ^= Win.GetHashCode();
		}
		if (TotalCoin != 0L)
		{
			num ^= TotalCoin.GetHashCode();
		}
		if (EnableUnlimitedMode)
		{
			num ^= EnableUnlimitedMode.GetHashCode();
		}
		if (IsLastStage)
		{
			num ^= IsLastStage.GetHashCode();
		}
		if (IsUnlimitedMode)
		{
			num ^= IsUnlimitedMode.GetHashCode();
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
		if (Win)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Win);
		}
		if (TotalCoin != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TotalCoin);
		}
		if (EnableUnlimitedMode)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(EnableUnlimitedMode);
		}
		if (IsLastStage)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsLastStage);
		}
		if (IsUnlimitedMode)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsUnlimitedMode);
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
		if (Win)
		{
			num += 2;
		}
		if (TotalCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCoin);
		}
		if (EnableUnlimitedMode)
		{
			num += 2;
		}
		if (IsLastStage)
		{
			num += 2;
		}
		if (IsUnlimitedMode)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchStageEnd other)
	{
		if (other != null)
		{
			if (other.Win)
			{
				Win = other.Win;
			}
			if (other.TotalCoin != 0L)
			{
				TotalCoin = other.TotalCoin;
			}
			if (other.EnableUnlimitedMode)
			{
				EnableUnlimitedMode = other.EnableUnlimitedMode;
			}
			if (other.IsLastStage)
			{
				IsLastStage = other.IsLastStage;
			}
			if (other.IsUnlimitedMode)
			{
				IsUnlimitedMode = other.IsUnlimitedMode;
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
				Win = input.ReadBool();
				break;
			case 16u:
				TotalCoin = input.ReadInt64();
				break;
			case 24u:
				EnableUnlimitedMode = input.ReadBool();
				break;
			case 32u:
				IsLastStage = input.ReadBool();
				break;
			case 40u:
				IsUnlimitedMode = input.ReadBool();
				break;
			}
		}
	}
}
