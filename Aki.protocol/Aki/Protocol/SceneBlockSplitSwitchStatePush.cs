using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneBlockSplitSwitchStatePush)]
public sealed class SceneBlockSplitSwitchStatePush : IMessage<SceneBlockSplitSwitchStatePush>, IMessage, IEquatable<SceneBlockSplitSwitchStatePush>, IDeepCloneable<SceneBlockSplitSwitchStatePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SwitchStateFieldNumber = 7;

	private ESceneBlockSwithState switchState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ESceneBlockSwithState SwitchState
	{
		get
		{
			return switchState_;
		}
		set
		{
			switchState_ = value;
		}
	}

	public static SceneBlockSplitSwitchStatePush Create()
	{
		return new SceneBlockSplitSwitchStatePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitSwitchStatePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitSwitchStatePush(SceneBlockSplitSwitchStatePush other)
		: this()
	{
		switchState_ = other.switchState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitSwitchStatePush Clone()
	{
		return new SceneBlockSplitSwitchStatePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneBlockSplitSwitchStatePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneBlockSplitSwitchStatePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SwitchState != other.SwitchState)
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
		if (SwitchState != ESceneBlockSwithState.BstateAll)
		{
			num ^= SwitchState.GetHashCode();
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
		if (SwitchState != ESceneBlockSwithState.BstateAll)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)SwitchState);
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
		if (SwitchState != ESceneBlockSwithState.BstateAll)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SwitchState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneBlockSplitSwitchStatePush other)
	{
		if (other != null)
		{
			if (other.SwitchState != ESceneBlockSwithState.BstateAll)
			{
				SwitchState = other.SwitchState;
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
			if (num != 56)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				SwitchState = (ESceneBlockSwithState)input.ReadEnum();
			}
		}
	}
}
