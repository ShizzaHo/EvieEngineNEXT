# Evie Engine NEXT · FPC

На объект игрока добавьте FPCController или DynamicFPCController. Для второго нужна вертикальная капсула с направлением Y. Назначьте Rigidbody, точку проверки земли и Transform камеры. Для капсулы высотой 2 м с центром на уровне пояса расположите Ground Check в центре и начните с Ground Distance 1,05 м.

На объект FPCCamera назначьте Player, Anchor Position на высоте глаз и Output Camera. Камера может находиться на дочернем объекте. Управление использует UnityEngine.Input и оси Horizontal, Vertical, Mouse X и Mouse Y.

## Движение и обзор

В примерах player имеет тип FPCController, dynamicPlayer — DynamicFPCController, view — FPCCamera.

~~~csharp
player.DisableMovement();
view.DisableLook();
view.LookAt(npc.transform);

// После диалога
view.EnableLook();
player.EnableMovement();
~~~

DisableMovement блокирует пользовательский ввод, включая прыжок. Гравитация, торможение и внешние силы продолжают действовать. DisableLook блокирует мышь, сохраняя программный поворот. Эти методы не управляют курсором.

~~~csharp
player.SetWalkSpeed(5f);
player.SetSprintSpeed(9f);
player.Teleport(spawn.position);
player.DisableJump();
player.EnableJump();
player.Jump();
player.AddImpulse(Vector3.up * 400f);
player.AddForce(Vector3.back, 300f);
~~~

Jump ставит запрос в буфер. Фактический прыжок вызывает Jumped, приземление вызывает Landed со скоростью падения в м/с. Импульс задаётся в Н·с и зависит от массы тела. Доступны Velocity, RelativeVelocity, IsMoving, IsGrounded и IsSprinting.

~~~csharp
dynamicPlayer.SetCrouch(true);
dynamicPlayer.SetCrouch(false);
~~~

RequestSlide() запрашивает подкат при спринте с достаточной скоростью и удерживает приседание. После него вызовите SetCrouch(false). Под низким потолком контроллер дождётся свободного места. Для проверки используйте IsCrouching и IsSliding.

## Анимации камеры

В инспекторе FPCCamera откройте «Анимации камеры». Кнопка «+ Добавить» создаёт отдельный экземпляр эффекта. Раскройте строку для настройки, снимите флажок для отключения или нажмите × для удаления. Сброс действует только на выбранный эффект. Для тряски доступна проверка в Play Mode.

Смещения задаются в метрах относительно горизонтального направления взгляда, углы и FOV — в градусах. Вклад активных эффектов суммируется. По горизонтали кривая задаёт фазу цикла, долю длительности или нормированную силу сигнала от 0 до 1. По вертикали задаётся множитель амплитуды.

~~~csharp
view.SetRotation(90f, -15f);
view.SetFOV(80f);
view.ResetFOV();
view.Shake(0.7f, 0.25f);
~~~

SetFOV меняет базовый угол обзора. ResetFOV восстанавливает исходное значение. Shake запускает все включённые слои Shake. Если они удалены, добавьте слой через инспектор или код.

~~~csharp
var effect = view.AddEffect(FPCAnimationType.Landing);
effect.weight = 0.5f;
effect.duration = 0.4f;
effect.enabled = false;
view.RemoveEffect(effect);
~~~

Список view.Animations доступен для перебора. Изменения, сделанные во время игры, действуют до конца сессии.

## Доступ через Instance

Включите Use Singleton отдельно у игрока и камеры. По умолчанию флажки сняты. После OnEnable доступен первый включённый компонент с флажком среди загруженных сцен. При отключении компонента или снятии флажка доступ переходит следующему подходящему экземпляру. Если такого нет, Instance возвращает null.

~~~csharp
FPCController.Instance?.DisableMovement();
FPCCamera.Instance?.DisableLook();
DynamicFPCController.Instance?.SetCrouch(true);
~~~

DynamicFPCController.Instance доступен только когда выбранный FPCController является DynamicFPCController. При выгрузке сцены объекты не переносятся в следующую.

## Склоны

Max Slope задаёт предельный угол подъёма в градусах от горизонтали. На более крутом склоне контроллер скользит вниз без нажатия Ctrl. Slope Gravity Multiplier управляет ускорением вдоль поверхности. Текущий угол доступен через SlopeAngle, состояние принудительного скольжения — через OnSteepSlope.

У DynamicFPCController при включённом Allow Slide можно удерживать Ctrl на проходимом склоне от Downhill Slide Angle без разбега. На спуске таймер подката не ограничивает движение. Max Slide Speed задаёт предел скорости скольжения, Slide Carry — долю скорости на выезде. На ровной поверхности действуют Slide Duration и Slide Braking. Нажатие назад прерывает инерционный выкат. Slide Turn Speed задаёт максимальную скорость поворота за камерой в градусах в секунду. По умолчанию 240, при 0 руление отключено.
