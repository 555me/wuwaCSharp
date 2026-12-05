using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LeaveSceneNotify)]
public sealed class LeaveSceneNotify : IMessage<LeaveSceneNotify>, IMessage, IEquatable<LeaveSceneNotify>, IDeepCloneable<LeaveSceneNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 7;

	private int playerId_;

	public const int SceneIdFieldNumber = 4;

	private string sceneId_ = "";

	public const int TransitionOptionFieldNumber = 12;

	private TransitionOptionPb transitionOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SceneId
	{
		get
		{
			return sceneId_;
		}
		set
		{
			sceneId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	public static LeaveSceneNotify Create()
	{
		return new LeaveSceneNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveSceneNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveSceneNotify(LeaveSceneNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		sceneId_ = other.sceneId_;
		transitionOption_ = ((other.transitionOption_ != null) ? other.transitionOption_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveSceneNotify Clone()
	{
		return new LeaveSceneNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LeaveSceneNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LeaveSceneNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (SceneId != other.SceneId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (SceneId.Length != 0)
		{
			num ^= SceneId.GetHashCode();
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
		if (SceneId.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(SceneId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PlayerId);
		}
		if (transitionOption_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)TransitionOption);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (SceneId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneId);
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
	public void MergeFrom(LeaveSceneNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.SceneId.Length != 0)
		{
			SceneId = other.SceneId;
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
			case 34u:
				SceneId = input.ReadString();
				break;
			case 56u:
				PlayerId = input.ReadInt32();
				break;
			case 98u:
				if (transitionOption_ == null)
				{
					TransitionOption = new TransitionOptionPb();
				}
				input.ReadMessage((IMessage)(object)TransitionOption);
				break;
			}
		}
	}
}
