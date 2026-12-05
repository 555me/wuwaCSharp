using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneFishPointInfoUpdateNotify)]
public sealed class SceneFishPointInfoUpdateNotify : IMessage<SceneFishPointInfoUpdateNotify>, IMessage, IEquatable<SceneFishPointInfoUpdateNotify>, IDeepCloneable<SceneFishPointInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneConfigIdFieldNumber = 11;

	private int sceneConfigId_;

	public const int FishPointFieldNumber = 3;

	private OneFishPointInfo fishPoint_;

	public const int IsRemoveFieldNumber = 9;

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
	public OneFishPointInfo FishPoint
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

	public static SceneFishPointInfoUpdateNotify Create()
	{
		return new SceneFishPointInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneFishPointInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneFishPointInfoUpdateNotify(SceneFishPointInfoUpdateNotify other)
		: this()
	{
		sceneConfigId_ = other.sceneConfigId_;
		fishPoint_ = ((other.fishPoint_ != null) ? other.fishPoint_.Clone() : null);
		isRemove_ = other.isRemove_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneFishPointInfoUpdateNotify Clone()
	{
		return new SceneFishPointInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneFishPointInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneFishPointInfoUpdateNotify other)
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
		if (fishPoint_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)FishPoint);
		}
		if (IsRemove)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsRemove);
		}
		if (SceneConfigId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SceneConfigId);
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
	public void MergeFrom(SceneFishPointInfoUpdateNotify other)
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
				FishPoint = new OneFishPointInfo();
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
			case 26u:
				if (fishPoint_ == null)
				{
					FishPoint = new OneFishPointInfo();
				}
				input.ReadMessage((IMessage)(object)FishPoint);
				break;
			case 72u:
				IsRemove = input.ReadBool();
				break;
			case 88u:
				SceneConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
