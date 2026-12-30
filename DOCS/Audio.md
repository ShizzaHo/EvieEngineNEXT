# Звук и настройки громкости

[Все разделы](README.md)

## Подключить источник звука

1. Найдите `Managers/AudioSettingsManager/GlobalAudio.mixer`.
2. В `AudioSource → Output` назначьте группу. Для выстрелов выберите `SFX`, для кнопок — `UI`.
3. В Play Mode измените громкость. Менеджер запускается автоматически до загрузки первой сцены.

| ID | Назначение |
|---|---|
| Master | Общая громкость |
| Music | Музыка |
| Ambient | Окружение |
| SFX | Игровые эффекты |
| UI | Интерфейс |
| TypeWriter | Звук печати текста |

```csharp
var audio = AudioSettingsManager.Instance;
audio.SetVolume("Music", 35f, true);
Debug.Log(audio.GetVolume("Music"));
```

API принимает проценты от 0 до 100. Третий параметр `true` сразу сохраняет настройку. Для нескольких изменений передайте `false` и в конце вызовите `Save()`. `ResetToDefaults()` восстановит значения из префаба.

## Сделать меню

Добавьте `AudioSettingsUI` на отдельный пустой контейнер под Canvas. Проверьте, что на сцене есть EventSystem. Без своих ссылок компонент использует текущий контейнер и префаб `EENEXT/AudioSlider`. Для единственного ползунка добавьте `AudioMixerSliderBinder`, задайте `Parameter Id` и назначьте Slider.

**Проверка.** Установите SFX в ноль. Если эффект слышен, проверьте Output его источника. Для нового канала имя `Exposed Parameter` в префабе менеджера должно совпадать с параметром микшера.

## Исходный код

[AudioMixerSliderBinder.cs](../EvieEngineNEXT/Managers/AudioSettingsManager/AudioMixerSliderBinder.cs) · [AudioSettingsManager.cs](../EvieEngineNEXT/Managers/AudioSettingsManager/AudioSettingsManager.cs) · [AudioSettingsUI.cs](../EvieEngineNEXT/Managers/AudioSettingsManager/AudioSettingsUI.cs)

[К оглавлению](README.md) · Далее — [Диалоги Einferia](Einferia.md)
