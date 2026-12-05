using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingSceneFishCageInfoUpdateNotify)]
public sealed class FishingSceneFishCageInfoUpdateNotify : IMessage<FishingSceneFishCageInfoUpdateNotify>, IMessage, IEquatable<FishingSceneFishCageInfoUpdateNotify>, IDeepCloneable<FishingSceneFishCageInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneConfigIdFieldNumber = 11;

	private int sceneConfigId_;

	public const int CageFieldNumber = 13;

	private OneFishCage cage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SceneConfigId
	{
		get
		{
			return sceneConfigId_;
		}
		set
		{
			sceneConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishCage Cage
	{
		get
		{
			return cage_;
		}
		set
		{
			cage_ = value;
		}
	}

	public static FishingSceneFishCageInfoUpdateNotify Create()
	{
		return new FishingSceneFishCageInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingSceneFishCageInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingSceneFishCageInfoUpdateNotify(FishingSceneFishCageInfoUpdateNotify other)
		: this()
	{
		sceneConfigId_ = other.sceneConfigId_;
		cage_ = ((other.cage_ != null) ? other.cage_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingSceneFishCageInfoUpdateNotify Clone()
	{
		return new FishingSceneFishCageInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingSceneFishCageInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingSceneFishCageInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SceneConfigId != other.SceneConfigId)
		{
			return false;
		}
		if (!object.Equals(Cage, other.Cage))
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
		if (SceneConfigId != 0)
		{
			num ^= SceneConfigId.GetHashCode();
		}
		if (cage_ != null)
		{
			num ^= Cage.GetHashCode();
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
		if (SceneConfigId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SceneConfigId);
		}
		if (cage_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Cage);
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
		if (SceneConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneConfigId);
		}
		if (cage_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Cage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingSceneFishCageInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SceneConfigId != 0)
		{
			SceneConfigId = other.SceneConfigId;
		}
		if (other.cage_ != null)
		{
			if (cage_ == null)
			{
				Cage = new OneFishCage();
			}
			Cage.MergeFrom(other.Cage);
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
			case 88u:
				SceneConfigId = input.ReadInt32();
				break;
			case 106u:
				if (cage_ == null)
				{
					Cage = new OneFishCage();
				}
				input.ReadMessage((IMessage)(object)Cage);
				break;
			}
		}
	}
}
