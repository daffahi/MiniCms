$(function () {
    $(".contact-form").on("submit", function (event) {
        event.preventDefault();

        const $form = $(this);
        const $result = $form.find(".contact-result");
        const $button = $form.find("button[type='submit']");

        $button.prop("disabled", true);
        $result.removeClass("text-success text-danger").text("");

        $.ajax({
            url: $form.attr("action"),
            type: "POST",
            data: $form.serialize()
        })
            .done(function (response) {
                $result.addClass("text-success").text(response.message);
                $form[0].reset();
            })
            .fail(function (xhr) {
                const message = xhr.responseJSON && xhr.responseJSON.message
                    ? xhr.responseJSON.message
                    : "Something went wrong. Please try again.";
                $result.addClass("text-danger").text(message);
            })
            .always(function () {
                $button.prop("disabled", false);
            });
    });
});