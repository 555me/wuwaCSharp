using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LightBlockByLocationOp : IMessage<LightBlockByLocationOp>, IMessage, IEquatable<LightBlockByLocationOp>, IDeepCloneable<LightBlockByLocationOp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int GridIndexFieldNumber = 2;

	private int gridIndex_;

	public const int FocusTimeFieldNumber = 3;

	private int focusTime_;

	public const int BackToPlayerFieldNumber = 4;

	private bool backToPlayer_;

	public const int GridsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_grids_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> grids_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GridIndex
	{
		get
		{
			return gridIndex_;
		}
		set
		{
			gridIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FocusTime
	{
		get
		{
			return focusTime_;
		}
		set
		{
			focusTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BackToPlayer
	{
		get
		{
			return backToPlayer_;
		}
		set
		{
			backToPlayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Grids => grids_;

	public static LightBlockByLocationOp Create()
	{
		return new LightBlockByLocationOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationOp(LightBlockByLocationOp other)
		: this()
	{
		configId_ = other.configId_;
		gridIndex_ = other.gridIndex_;
		focusTime_ = other.focusTime_;
		backToPlayer_ = other.backToPlayer_;
		grids_ = other.grids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationOp Clone()
	{
		return new LightBlockByLocationOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LightBlockByLocationOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LightBlockByLocationOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (GridIndex != other.GridIndex)
		{
			return false;
		}
		if (FocusTime != other.FocusTime)
		{
			return false;
		}
		if (BackToPlayer != other.BackToPlayer)
		{
			return false;
		}
		if (!grids_.Equals(other.grids_))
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (GridIndex != 0)
		{
			num ^= GridIndex.GetHashCode();
		}
		if (FocusTime != 0)
		{
			num ^= FocusTime.GetHashCode();
		}
		if (BackToPlayer)
		{
			num ^= BackToPlayer.GetHashCode();
		}
		num ^= ((object)grids_).GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (GridIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(GridIndex);
		}
		if (FocusTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FocusTime);
		}
		if (BackToPlayer)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(BackToPlayer);
		}
		grids_.WriteTo(ref output, _repeated_grids_codec);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (GridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridIndex);
		}
		if (FocusTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FocusTime);
		}
		if (BackToPlayer)
		{
			num += 2;
		}
		num += grids_.CalculateSize(_repeated_grids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LightBlockByLocationOp other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.GridIndex != 0)
			{
				GridIndex = other.GridIndex;
			}
			if (other.FocusTime != 0)
			{
				FocusTime = other.FocusTime;
			}
			if (other.BackToPlayer)
			{
				BackToPlayer = other.BackToPlayer;
			}
			grids_.Add((IEnumerable<int>)other.grids_);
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
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				GridIndex = input.ReadInt32();
				break;
			case 24u:
				FocusTime = input.ReadInt32();
				break;
			case 32u:
				BackToPlayer = input.ReadBool();
				break;
			case 40u:
			case 42u:
				grids_.AddEntriesFrom(ref input, _repeated_grids_codec);
				break;
			}
		}
	}
}
