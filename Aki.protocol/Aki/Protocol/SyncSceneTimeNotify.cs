using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SyncSceneTimeNotify)]
public sealed class SyncSceneTimeNotify : IMessage<SyncSceneTimeNotify>, IMessage, IEquatable<SyncSceneTimeNotify>, IDeepCloneable<SyncSceneTimeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TimeInfoFieldNumber = 7;

	private SceneTimeInfo timeInfo_;

	public const int ShowUiFieldNumber = 14;

	private bool showUi_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTimeInfo TimeInfo
	{
		get
		{
			return timeInfo_;
		}
		set
		{
			timeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowUi
	{
		get
		{
			return showUi_;
		}
		set
		{
			showUi_ = value;
		}
	}

	public static SyncSceneTimeNotify Create()
	{
		return new SyncSceneTimeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SyncSceneTimeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SyncSceneTimeNotify(SyncSceneTimeNotify other)
		: this()
	{
		timeInfo_ = ((other.timeInfo_ != null) ? other.timeInfo_.Clone() : null);
		showUi_ = other.showUi_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SyncSceneTimeNotify Clone()
	{
		return new SyncSceneTimeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SyncSceneTimeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SyncSceneTimeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TimeInfo, other.TimeInfo))
		{
			return false;
		}
		if (ShowUi != other.ShowUi)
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
		if (timeInfo_ != null)
		{
			num ^= TimeInfo.GetHashCode();
		}
		if (ShowUi)
		{
			num ^= ShowUi.GetHashCode();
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
		if (timeInfo_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)TimeInfo);
		}
		if (ShowUi)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(ShowUi);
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
		if (timeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimeInfo);
		}
		if (ShowUi)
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
	public void MergeFrom(SyncSceneTimeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.timeInfo_ != null)
		{
			if (timeInfo_ == null)
			{
				TimeInfo = new SceneTimeInfo();
			}
			TimeInfo.MergeFrom(other.TimeInfo);
		}
		if (other.ShowUi)
		{
			ShowUi = other.ShowUi;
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
			case 58u:
				if (timeInfo_ == null)
				{
					TimeInfo = new SceneTimeInfo();
				}
				input.ReadMessage((IMessage)(object)TimeInfo);
				break;
			case 112u:
				ShowUi = input.ReadBool();
				break;
			}
		}
	}
}
