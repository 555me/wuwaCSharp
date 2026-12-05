using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LightBlockByLocationParam : IMessage<LightBlockByLocationParam>, IMessage, IEquatable<LightBlockByLocationParam>, IDeepCloneable<LightBlockByLocationParam>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GridIndexFieldNumber = 1;

	private int gridIndex_;

	public const int FocusTimeFieldNumber = 2;

	private int focusTime_;

	public const int BackToPlayerFieldNumber = 3;

	private bool backToPlayer_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static LightBlockByLocationParam Create()
	{
		return new LightBlockByLocationParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationParam(LightBlockByLocationParam other)
		: this()
	{
		gridIndex_ = other.gridIndex_;
		focusTime_ = other.focusTime_;
		backToPlayer_ = other.backToPlayer_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationParam Clone()
	{
		return new LightBlockByLocationParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LightBlockByLocationParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LightBlockByLocationParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (GridIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GridIndex);
		}
		if (FocusTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FocusTime);
		}
		if (BackToPlayer)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(BackToPlayer);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LightBlockByLocationParam other)
	{
		if (other != null)
		{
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
				GridIndex = input.ReadInt32();
				break;
			case 16u:
				FocusTime = input.ReadInt32();
				break;
			case 24u:
				BackToPlayer = input.ReadBool();
				break;
			}
		}
	}
}
