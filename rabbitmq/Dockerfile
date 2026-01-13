FROM rabbitmq:3.13-management

RUN apt-get update \
  && apt-get install -y --no-install-recommends curl ca-certificates file unzip \
  && rm -rf /var/lib/apt/lists/*

ARG DELAYED_PLUGIN_VERSION=3.13.0

RUN curl -fL -o /opt/rabbitmq/plugins/rabbitmq_delayed_message_exchange.ez \
  https://github.com/rabbitmq/rabbitmq-delayed-message-exchange/releases/download/v${DELAYED_PLUGIN_VERSION}/rabbitmq_delayed_message_exchange-${DELAYED_PLUGIN_VERSION}.ez

RUN file /opt/rabbitmq/plugins/rabbitmq_delayed_message_exchange.ez \
  && unzip -t /opt/rabbitmq/plugins/rabbitmq_delayed_message_exchange.ez >/dev/null

RUN rabbitmq-plugins enable --offline rabbitmq_delayed_message_exchange
