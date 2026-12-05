using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneTempFishPointInfoUpdateNotify)]
public sealed class SceneTempFishPointInfoUpdateNotify : IMessage<SceneTempFishPointInfoUpdateNotify>, IMessage, IEquatable<SceneTempFishPointInfoUpdateNotify>, IDeepCloneable<SceneTempFishPointInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneConfigIdFieldNumber = 3;

	private int sceneConfigId_;

	public const int FishPointFieldNumber = 12;

	private TempFishPointInfo fishPoint_;

	public const int IsRemoveFieldNumber = 11;

	private bool isRemove_;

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
	public TempFishPointInfo FishPoint
	{
		get
		{
			return fishPoint_;
		}
		set
		{
			fishPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRemove
	{
		get
		{
			return isRemove_;
		}
		set
		{
			isRemove_ = value;
		}
	}

	public static SceneTempFishPointInfoUpdateNotify Create()
	{
		return new SceneTempFishPointInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTempFishPointInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTempFishPointInfoUpdateNotify(SceneTempFishPointInfoUpdateNotify other)
		: this()
	{
		sceneConfigId_ = other.sceneConfigId_;
		fishPoint_ = ((other.fishPoint_ != null) ? other.fishPoint_.Clone() : null);
		isRemove_ = other.isRemove_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTempFishPointInfoUpdateNotify Clone()
	{
		return new SceneTempFishPointInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneTempFishPointInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneTempFishPointInfoUpdateNotify other)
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
		if (!object.Equals(FishPoint, other.FishPoint))
		{
			return false;
		}
		if (IsRemove != other.IsRemove)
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
		if (fishPoint_ != null)
		{
			num ^= FishPoint.GetHashCode();
		}
		if (IsRemove)
		{
			num ^= IsRemove.GetHashCode();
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
			output.WriteRawTag((byte)24);
			output.WriteInt32(SceneConfigId);
		}
		if (IsRemove)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsRemove);
		}
		if (fishPoint_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)FishPoint);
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
		if (fishPoint_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FishPoint);
		}
		if (IsRemove)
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
	public void MergeFrom(SceneTempFishPointInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SceneConfigId != 0)
		{
			SceneConfigId = other.SceneConfigId;
		}
		if (other.fishPoint_ != null)
		{
			if (fishPoint_ == null)
			{
				FishPoint = new TempFishPointInfo();
			}
			FishPoint.MergeFrom(other.FishPoint);
		}
		if (other.IsRemove)
		{
			IsRemove = other.IsRemove;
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
			case 24u:
				SceneConfigId = input.ReadInt32();
				break;
			case 88u:
				IsRemove = input.ReadBool();
				break;
			case 98u:
				if (fishPoint_ == null)
				{
					FishPoint = new TempFishPointInfo();
				}
				input.ReadMessage((IMessage)(object)FishPoint);
				break;
			}
		}
	}
}
