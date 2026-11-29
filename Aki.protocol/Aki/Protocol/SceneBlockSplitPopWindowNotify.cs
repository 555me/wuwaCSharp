using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneBlockSplitPopWindowNotify)]
public sealed class SceneBlockSplitPopWindowNotify : IMessage<SceneBlockSplitPopWindowNotify>, IMessage, IEquatable<SceneBlockSplitPopWindowNotify>, IDeepCloneable<SceneBlockSplitPopWindowNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WindowTypeFieldNumber = 13;

	private ESceneBlockSplitPopWindowType windowType_;

	public const int BlockIdFieldNumber = 11;

	private int blockId_;

	public const int Param1FieldNumber = 15;

	private int param1_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ESceneBlockSplitPopWindowType WindowType
	{
		get
		{
			return windowType_;
		}
		set
		{
			windowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlockId
	{
		get
		{
			return blockId_;
		}
		set
		{
			blockId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Param1
	{
		get
		{
			return param1_;
		}
		set
		{
			param1_ = value;
		}
	}

	public static SceneBlockSplitPopWindowNotify Create()
	{
		return new SceneBlockSplitPopWindowNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitPopWindowNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitPopWindowNotify(SceneBlockSplitPopWindowNotify other)
		: this()
	{
		windowType_ = other.windowType_;
		blockId_ = other.blockId_;
		param1_ = other.param1_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitPopWindowNotify Clone()
	{
		return new SceneBlockSplitPopWindowNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneBlockSplitPopWindowNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneBlockSplitPopWindowNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WindowType != other.WindowType)
		{
			return false;
		}
		if (BlockId != other.BlockId)
		{
			return false;
		}
		if (Param1 != other.Param1)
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
		if (WindowType != ESceneBlockSplitPopWindowType.Map)
		{
			num ^= WindowType.GetHashCode();
		}
		if (BlockId != 0)
		{
			num ^= BlockId.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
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
		if (BlockId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(BlockId);
		}
		if (WindowType != ESceneBlockSplitPopWindowType.Map)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)WindowType);
		}
		if (Param1 != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Param1);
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
		if (WindowType != ESceneBlockSplitPopWindowType.Map)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WindowType);
		}
		if (BlockId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlockId);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneBlockSplitPopWindowNotify other)
	{
		if (other != null)
		{
			if (other.WindowType != ESceneBlockSplitPopWindowType.Map)
			{
				WindowType = other.WindowType;
			}
			if (other.BlockId != 0)
			{
				BlockId = other.BlockId;
			}
			if (other.Param1 != 0)
			{
				Param1 = other.Param1;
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
			case 88u:
				BlockId = input.ReadInt32();
				break;
			case 104u:
				WindowType = (ESceneBlockSplitPopWindowType)input.ReadEnum();
				break;
			case 120u:
				Param1 = input.ReadInt32();
				break;
			}
		}
	}
}
