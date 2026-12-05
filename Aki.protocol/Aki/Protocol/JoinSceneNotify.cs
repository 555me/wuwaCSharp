using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.JoinSceneNotify)]
public sealed class JoinSceneNotify : IMessage<JoinSceneNotify>, IMessage, IEquatable<JoinSceneNotify>, IDeepCloneable<JoinSceneNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneInfoFieldNumber = 11;

	private SceneInformation sceneInfo_;

	public const int MaxEntityIdFieldNumber = 6;

	private long maxEntityId_;

	public const int TransitionOptionFieldNumber = 3;

	private TransitionOptionPb transitionOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneInformation SceneInfo
	{
		get
		{
			return sceneInfo_;
		}
		set
		{
			sceneInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MaxEntityId
	{
		get
		{
			return maxEntityId_;
		}
		set
		{
			maxEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionOptionPb TransitionOption
	{
		get
		{
			return transitionOption_;
		}
		set
		{
			transitionOption_ = value;
		}
	}

	public static JoinSceneNotify Create()
	{
		return new JoinSceneNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinSceneNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinSceneNotify(JoinSceneNotify other)
		: this()
	{
		sceneInfo_ = ((other.sceneInfo_ != null) ? other.sceneInfo_.Clone() : null);
		maxEntityId_ = other.maxEntityId_;
		transitionOption_ = ((other.transitionOption_ != null) ? other.transitionOption_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinSceneNotify Clone()
	{
		return new JoinSceneNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JoinSceneNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JoinSceneNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SceneInfo, other.SceneInfo))
		{
			return false;
		}
		if (MaxEntityId != other.MaxEntityId)
		{
			return false;
		}
		if (!object.Equals(TransitionOption, other.TransitionOption))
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
		if (sceneInfo_ != null)
		{
			num ^= SceneInfo.GetHashCode();
		}
		if (MaxEntityId != 0L)
		{
			num ^= MaxEntityId.GetHashCode();
		}
		if (transitionOption_ != null)
		{
			num ^= TransitionOption.GetHashCode();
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
		if (transitionOption_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TransitionOption);
		}
		if (MaxEntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(MaxEntityId);
		}
		if (sceneInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SceneInfo);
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
		if (sceneInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneInfo);
		}
		if (MaxEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxEntityId);
		}
		if (transitionOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionOption);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JoinSceneNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.sceneInfo_ != null)
		{
			if (sceneInfo_ == null)
			{
				SceneInfo = new SceneInformation();
			}
			SceneInfo.MergeFrom(other.SceneInfo);
		}
		if (other.MaxEntityId != 0L)
		{
			MaxEntityId = other.MaxEntityId;
		}
		if (other.transitionOption_ != null)
		{
			if (transitionOption_ == null)
			{
				TransitionOption = new TransitionOptionPb();
			}
			TransitionOption.MergeFrom(other.TransitionOption);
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
			case 26u:
				if (transitionOption_ == null)
				{
					TransitionOption = new TransitionOptionPb();
				}
				input.ReadMessage((IMessage)(object)TransitionOption);
				break;
			case 48u:
				MaxEntityId = input.ReadInt64();
				break;
			case 90u:
				if (sceneInfo_ == null)
				{
					SceneInfo = new SceneInformation();
				}
				input.ReadMessage((IMessage)(object)SceneInfo);
				break;
			}
		}
	}
}
