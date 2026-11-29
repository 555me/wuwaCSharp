using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomCollectReward : IMessage<PhantomCollectReward>, IMessage, IEquatable<PhantomCollectReward>, IDeepCloneable<PhantomCollectReward>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		Progress = 3
	}

	private static readonly MessageParser<PhantomCollectReward> _parser = new MessageParser<PhantomCollectReward>((Func<PhantomCollectReward>)(() => new PhantomCollectReward()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private PhantomCollectRewardType type_;

	public const int StateFieldNumber = 2;

	private SignState state_;

	public const int ProgressFieldNumber = 3;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomCollectReward> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectRewardType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectProgress Progress
	{
		get
		{
			if (dataCase_ != DataOneofCase.Progress)
			{
				return null;
			}
			return (PhantomCollectProgress)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Progress : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static PhantomCollectReward Create()
	{
		return new PhantomCollectReward();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectReward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectReward(PhantomCollectReward other)
		: this()
	{
		type_ = other.type_;
		state_ = other.state_;
		if (other.DataCase == DataOneofCase.Progress)
		{
			Progress = other.Progress.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectReward Clone()
	{
		return new PhantomCollectReward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomCollectReward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomCollectReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (!object.Equals(Progress, other.Progress))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (Type != PhantomCollectRewardType.PhantomsCollect)
		{
			num ^= Type.GetHashCode();
		}
		if (State != SignState.Lock)
		{
			num ^= State.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Progress)
		{
			num ^= Progress.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (Type != PhantomCollectRewardType.PhantomsCollect)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (State != SignState.Lock)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)State);
		}
		if (dataCase_ == DataOneofCase.Progress)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Progress);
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
		if (Type != PhantomCollectRewardType.PhantomsCollect)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (State != SignState.Lock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (dataCase_ == DataOneofCase.Progress)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Progress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomCollectReward other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != PhantomCollectRewardType.PhantomsCollect)
		{
			Type = other.Type;
		}
		if (other.State != SignState.Lock)
		{
			State = other.State;
		}
		if (other.DataCase == DataOneofCase.Progress)
		{
			if (Progress == null)
			{
				Progress = new PhantomCollectProgress();
			}
			Progress.MergeFrom(other.Progress);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				Type = (PhantomCollectRewardType)input.ReadEnum();
				break;
			case 16u:
				State = (SignState)input.ReadEnum();
				break;
			case 26u:
			{
				PhantomCollectProgress phantomCollectProgress = new PhantomCollectProgress();
				if (dataCase_ == DataOneofCase.Progress)
				{
					phantomCollectProgress.MergeFrom(Progress);
				}
				input.ReadMessage((IMessage)(object)phantomCollectProgress);
				Progress = phantomCollectProgress;
				break;
			}
			}
		}
	}
}
