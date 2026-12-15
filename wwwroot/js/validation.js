$.validator.addMethod("validbirthday", function (value, element, params) {
    return this.optional(element) || (value >= params.min && value <= params.max);
});
$.validator.unobtrusive.adapters.add("validbirthday", ["min", "max"], function (options) {
    options.rules.validbirthday = options.params;
    options.messages.validbirthday = options.message;
});

$.validator.addMethod("validsvnr", function (value, element) {
    if (this.optional(element)) return true;
    if (!/^[1-9]\d{9}$/.test(value)) return false;

    var weights = [3, 7, 9, 0, 5, 8, 4, 2, 1, 6];
    var sum = 0;
    for (var i = 0; i < 10; i++) sum += Number(value[i]) * weights[i];
    return sum % 11 === Number(value[3]);
});
$.validator.unobtrusive.adapters.addBool("validsvnr");

$.validator.addMethod("svnrbirthday", function (value, element, otherName) {
    if (this.optional(element) || !/^[1-9]\d{9}$/.test(value)) return true;

    var birthday = $(element.form).find("[name='" + otherName + "']").val();
    if (!birthday) return true;

    var day = value.substr(4, 2), month = value.substr(6, 2), year = value.substr(8, 2);
    var bDay = birthday.substr(8, 2), bMonth = birthday.substr(5, 2), bYear = birthday.substr(2, 2);

    var monthOk = month === bMonth || ["13", "14", "15"].includes(month);
    return day === bDay && monthOk && year === bYear;
});
$.validator.unobtrusive.adapters.addSingleVal("svnrbirthday", "other");

$(document).on("input change", "input[type=date]", function () {
    $(this).valid();
    $(this.form).find("[data-val-svnrbirthday]").filter(function () { return this.value; }).valid();
});