using System;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class DangoPerformEffectConfig
{
	public string EffectPath = "";

	public EDangoPerformLocationType PerformLocationType = EDangoPerformLocationType.当前团子位置;

	public Vector LocationOffset = Vector.Create();

	public Nullable AttachSocket;

	public int DelayTime;
}
