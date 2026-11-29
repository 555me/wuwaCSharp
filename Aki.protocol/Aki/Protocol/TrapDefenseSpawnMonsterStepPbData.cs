using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseSpawnMonsterStepPbData : IMessage<TrapDefenseSpawnMonsterStepPbData>, IMessage, IEquatable<TrapDefenseSpawnMonsterStepPbData>, IDeepCloneable<TrapDefenseSpawnMonsterStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EndCountdownSecondFieldNumber = 1;

	private int endCountdownSecond_;

	public const int IsWarningPrepareStyleFieldNumber = 2;

	private bool isWarningPrepareStyle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndCountdownSecond
	{
		get
		{
			return endCountdownSecond_;
		}
		set
		{
			endCountdownSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsWarningPrepareStyle
	{
		get
		{
			return isWarningPrepareStyle_;
		}
		set
		{
			isWarningPrepareStyle_ = value;
		}
	}

	public static TrapDefenseSpawnMonsterStepPbData Create()
	{
		return new TrapDefenseSpawnMonsterStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterStepPbData(TrapDefenseSpawnMonsterStepPbData other)
		: this()
	{
		endCountdownSecond_ = other.endCountdownSecond_;
		isWarningPrepareStyle_ = other.isWarningPrepareStyle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterStepPbData Clone()
	{
		return new TrapDefenseSpawnMonsterStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseSpawnMonsterStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseSpawnMonsterStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EndCountdownSecond != other.EndCountdownSecond)
		{
			return false;
		}
		if (IsWarningPrepareStyle != other.IsWarningPrepareStyle)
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
		if (EndCountdownSecond != 0)
		{
			num ^= EndCountdownSecond.GetHashCode();
		}
		if (IsWarningPrepareStyle)
		{
			num ^= IsWarningPrepareStyle.GetHashCode();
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
		if (EndCountdownSecond != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EndCountdownSecond);
		}
		if (IsWarningPrepareStyle)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsWarningPrepareStyle);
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
		if (EndCountdownSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndCountdownSecond);
		}
		if (IsWarningPrepareStyle)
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
	public void MergeFrom(TrapDefenseSpawnMonsterStepPbData other)
	{
		if (other != null)
		{
			if (other.EndCountdownSecond != 0)
			{
				EndCountdownSecond = other.EndCountdownSecond;
			}
			if (other.IsWarningPrepareStyle)
			{
				IsWarningPrepareStyle = other.IsWarningPrepareStyle;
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
				EndCountdownSecond = input.ReadInt32();
				break;
			case 16u:
				IsWarningPrepareStyle = input.ReadBool();
				break;
			}
		}
	}
}
