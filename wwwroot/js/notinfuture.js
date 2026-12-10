// Клієнтська версія власного атрибута [NotInFuture].
// Правило "notinfuture" відповідає атрибуту data-val-notinfuture, який генерує IClientModelValidator.
(function ($) {
    function todayIso() {
        var d = new Date();
        var m = ('0' + (d.getMonth() + 1)).slice(-2);
        var day = ('0' + d.getDate()).slice(-2);
        return d.getFullYear() + '-' + m + '-' + day;
    }

    $.validator.addMethod('notinfuture', function (value) {
        if (!value) return true;            // порожнє значення перевіряє required
        return value <= todayIso();         // рядки формату yyyy-MM-dd порівнюються коректно
    });

    $.validator.unobtrusive.adapters.addBool('notinfuture');
})(jQuery);
