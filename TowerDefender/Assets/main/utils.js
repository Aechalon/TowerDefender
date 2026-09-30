const utils = {
  showToastInScene: (scene, message, duration = 1000, displayTime = 2000) => {
    const centerX = scene.sys.game.config.width / 2;
    const centerY = scene.sys.game.config.height / 2;

    // Create a text element for the toast message
    const toast = scene.add
      .text(centerX, centerY, message, {
        fontSize: "14px",
        fill: "#fff",
        backgroundColor: "rgba(0, 0, 0, 0.7)",
        padding: { x: 10, y: 10 },
        align: "center",
      })
      .setOrigin(0.5);

    // Set a timer to delay the fade out
    scene.time.delayedCall(displayTime, () => {
      // Add a fade out tween
      scene.tweens.add({
        targets: toast,
        alpha: { from: 1, to: 0 },
        ease: "Cubic.easeOut",
        duration: duration,
        onComplete: () => {
          toast.destroy(); // Destroy the toast element after the tween completes
        },
      });
    });
  },
};

export default utils;
